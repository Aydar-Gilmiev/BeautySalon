using BeautySalon.Models;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.EntityFrameworkCore;

namespace BeautySalon;

public partial class CRUDAppointment : Window
{
    bool IsEditMode;

    public CRUDAppointment()
    {
        InitializeComponent();
        IsEditMode = Session.Appointment != null;
        CancelButton.IsVisible = IsEditMode;
        StatusBox.ItemsSource = new[] { "Ожидает", "Подтверждено", "Завершено", "Отменено" };
        StatusBox.SelectedIndex = 0;
        DateBox.SelectedDate = DateTime.Today;
        TimeBox.SelectedTime = new TimeSpan(10, 0, 0);
        try
        {
            using var db = new ExamContext();
            ClientBox.ItemsSource = db.Clients.ToList();
            EmployeeBox.ItemsSource = db.Employees.ToList();
            ServiceBox.ItemsSource = db.Services.ToList();
            if (IsEditMode)
            {
                var appointment = db.Appointments.Find(Session.Appointment!.Id);
                if (appointment == null)
                {
                    ErrorText.Text = "Запись больше не найдена. Откройте список заново.";
                    return;
                }
                Session.Appointment = appointment;
                ClientBox.SelectedItem = db.Clients.Find(Session.Appointment!.ClientId);
                EmployeeBox.SelectedItem = db.Employees.Find(Session.Appointment.EmployeeId);
                ServiceBox.SelectedItem = db.Services.Find(Session.Appointment.ServiceId);
                DateBox.SelectedDate = Session.Appointment.StartsAt.Date;
                TimeBox.SelectedTime = Session.Appointment.StartsAt.TimeOfDay;
                StatusBox.SelectedItem = Session.Appointment.Status;
            }
            ShowServiceInfo();
        }
        catch { ErrorText.Text = "Не удалось загрузить справочники. Проверьте подключение."; }
    }

    private void ShowServiceInfo()
    {
        if (ServiceInfoText == null) return;
        if (ServiceBox.SelectedItem is not Service selected) return;
        if (IsEditMode && Session.Appointment!.ServiceId == selected.Id)
            ServiceInfoText.Text = $"Условия записи: {Session.Appointment.Price:N2} ₽, {(int)(Session.Appointment.EndsAt - Session.Appointment.StartsAt).TotalMinutes} мин.";
        else
            ServiceInfoText.Text = $"Цена: {selected.Price:N2} ₽, длительность: {selected.DurationMinutes} мин.";
    }

    private void Service_Changed(object? sender, SelectionChangedEventArgs e) => ShowServiceInfo();

    private void Save_Click(object? sender, RoutedEventArgs e)
    {
        if (ClientBox.SelectedItem is not Client client || EmployeeBox.SelectedItem is not Employee employee
            || ServiceBox.SelectedItem is not Service service || DateBox.SelectedDate == null
            || TimeBox.SelectedTime == null || StatusBox.SelectedItem is not string status)
        {
            ErrorText.Text = "Выберите клиента, мастера, услугу, дату, время и статус.";
            return;
        }
        try
        {
            using var db = new ExamContext();
            using var transaction = db.Database.BeginTransaction();
            // Сначала блокируем мастера, затем проверяем свободное время.
            db.Database.ExecuteSqlInterpolated($"SELECT id FROM employees WHERE id={employee.Id} FOR UPDATE");
            var item = IsEditMode ? db.Appointments.Find(Session.Appointment!.Id) : new Appointment();
            if (item == null) { ErrorText.Text = "Запись больше не найдена."; return; }
            var currentService = db.Services.Find(service.Id);
            if (currentService == null) { ErrorText.Text = "Услуга больше не найдена."; return; }
            var start = DateTime.SpecifyKind(DateBox.SelectedDate.Value.Date.Add(TimeBox.SelectedTime.Value), DateTimeKind.Unspecified);
            decimal price = currentService.Price;
            int duration = currentService.DurationMinutes;
            if (IsEditMode && item.ServiceId == service.Id)
            {
                price = item.Price;
                duration = (int)(item.EndsAt - item.StartsAt).TotalMinutes;
            }
            var end = start.AddMinutes(duration);
            var date = DateOnly.FromDateTime(start);
            var startTime = TimeOnly.FromDateTime(start);
            var endTime = TimeOnly.FromDateTime(end);
            if (status != "Отменено")
            {
                if (start.Date != end.Date || !db.WorkSchedules.Any(w => w.EmployeeId == employee.Id
                    && w.WorkDate == date && w.StartTime <= startTime && w.EndTime >= endTime))
                {
                    ErrorText.Text = "Процедура целиком должна помещаться в рабочую смену мастера.";
                    return;
                }
                int id = IsEditMode ? item.Id : 0;
                if (db.Appointments.Any(a => a.EmployeeId == employee.Id && a.Id != id
                    && a.Status != "Отменено" && a.StartsAt < end && a.EndsAt > start))
                {
                    ErrorText.Text = "Мастер занят в этот промежуток. Выберите другое время.";
                    return;
                }
            }
            item.ClientId = client.Id;
            item.EmployeeId = employee.Id;
            item.ServiceId = service.Id;
            item.StartsAt = start;
            item.EndsAt = end;
            item.Price = price;
            item.Status = status;
            if (!IsEditMode) item.Notes = "";
            if (!IsEditMode) db.Appointments.Add(item);
            db.SaveChanges();
            transaction.Commit();
            Session.Appointment = null;
            Close();
        }
        catch { ErrorText.Text = "Не удалось сохранить запись. Проверьте подключение и актуальность выбранных данных."; }
    }

    private async void Cancel_Click(object? sender, RoutedEventArgs e)
    {
        if (Session.Appointment == null) return;
        if (!await new ConfirmWindow("Отменить запись? Время мастера освободится, запись останется в истории.").ShowDialog<bool>(this)) return;
        try
        {
            using var db = new ExamContext();
            using var transaction = db.Database.BeginTransaction();
            var item = db.Appointments.Find(Session.Appointment.Id);
            if (item == null) return;
            db.Database.ExecuteSqlInterpolated($"SELECT id FROM employees WHERE id={item.EmployeeId} FOR UPDATE");
            item.Status = "Отменено";
            db.SaveChanges();
            transaction.Commit();
            Session.Appointment = null;
            Close();
        }
        catch { ErrorText.Text = "Не удалось отменить запись. Проверьте подключение."; }
    }

    private void Back_Click(object? sender, RoutedEventArgs e) => Close();
}
