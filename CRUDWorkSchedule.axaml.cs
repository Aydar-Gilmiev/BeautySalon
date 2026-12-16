using BeautySalon.Models;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.EntityFrameworkCore;

namespace BeautySalon;

public partial class CRUDWorkSchedule : Window
{
    bool IsEditMode;

    public CRUDWorkSchedule()
    {
        InitializeComponent();
        IsEditMode = Session.WorkSchedule != null;
        DeleteButton.IsVisible = IsEditMode;
        DateBox.SelectedDate = DateTime.Today;
        StartBox.SelectedTime = new TimeSpan(9, 0, 0);
        EndBox.SelectedTime = new TimeSpan(19, 0, 0);
        try
        {
            using var db = new ExamContext();
            EmployeeBox.ItemsSource = db.Employees.ToList();
            if (IsEditMode)
            {
                var schedule = db.WorkSchedules.Find(Session.WorkSchedule!.Id);
                if (schedule == null)
                {
                    ErrorText.Text = "Рабочий день больше не найден. Откройте список заново.";
                    return;
                }
                Session.WorkSchedule = schedule;
                EmployeeBox.SelectedItem = db.Employees.Find(Session.WorkSchedule!.EmployeeId);
                DateBox.SelectedDate = Session.WorkSchedule.WorkDate.ToDateTime(TimeOnly.MinValue);
                StartBox.SelectedTime = Session.WorkSchedule.StartTime.ToTimeSpan();
                EndBox.SelectedTime = Session.WorkSchedule.EndTime.ToTimeSpan();
                EmployeeBox.IsEnabled = false;
                DateBox.IsEnabled = false;
            }
        }
        catch { ErrorText.Text = "Не удалось загрузить мастеров. Проверьте подключение."; }
    }

    private void Save_Click(object? sender, RoutedEventArgs e)
    {
        if (EmployeeBox.SelectedItem is not Employee employee || DateBox.SelectedDate == null
            || StartBox.SelectedTime == null || EndBox.SelectedTime == null)
        {
            ErrorText.Text = "Выберите мастера, дату и время работы.";
            return;
        }
        var date = DateOnly.FromDateTime(DateBox.SelectedDate.Value);
        var start = TimeOnly.FromTimeSpan(StartBox.SelectedTime.Value);
        var end = TimeOnly.FromTimeSpan(EndBox.SelectedTime.Value);
        if (end <= start)
        {
            ErrorText.Text = "Конец смены должен быть позже начала, в пределах одного дня.";
            return;
        }
        try
        {
            using var db = new ExamContext();
            using var transaction = db.Database.BeginTransaction();
            db.Database.ExecuteSqlInterpolated($"SELECT id FROM employees WHERE id={employee.Id} FOR UPDATE");
            int id = IsEditMode ? Session.WorkSchedule!.Id : 0;
            if (db.WorkSchedules.Any(w => w.EmployeeId == employee.Id && w.WorkDate == date && w.Id != id))
            {
                ErrorText.Text = "У мастера уже есть рабочая смена на эту дату.";
                return;
            }
            var dayStart = date.ToDateTime(TimeOnly.MinValue);
            var dayEnd = dayStart.AddDays(1);
            var shiftStart = date.ToDateTime(start);
            var shiftEnd = date.ToDateTime(end);
            if (db.Appointments.Any(a => a.EmployeeId == employee.Id && a.Status != "Отменено"
                && a.StartsAt >= dayStart && a.StartsAt < dayEnd && (a.StartsAt < shiftStart || a.EndsAt > shiftEnd)))
            {
                ErrorText.Text = "Существующие записи окажутся за границами смены. Сначала перенесите или отмените их.";
                return;
            }
            var item = IsEditMode ? db.WorkSchedules.Find(id) : new WorkSchedule();
            if (item == null) { ErrorText.Text = "Рабочий день больше не найден."; return; }
            item.EmployeeId = employee.Id;
            item.WorkDate = date;
            item.StartTime = start;
            item.EndTime = end;
            if (!IsEditMode) db.WorkSchedules.Add(item);
            db.SaveChanges();
            transaction.Commit();
            Session.WorkSchedule = null;
            Close();
        }
        catch { ErrorText.Text = "Не удалось сохранить расписание. Проверьте подключение и выбранного мастера."; }
    }

    private async void Delete_Click(object? sender, RoutedEventArgs e)
    {
        if (Session.WorkSchedule == null) return;
        if (!await new ConfirmWindow("Удалить рабочий день? День с неотменёнными посещениями удалить нельзя.").ShowDialog<bool>(this)) return;
        try
        {
            using var db = new ExamContext();
            using var transaction = db.Database.BeginTransaction();
            var item = db.WorkSchedules.Find(Session.WorkSchedule.Id);
            if (item == null) return;
            db.Database.ExecuteSqlInterpolated($"SELECT id FROM employees WHERE id={item.EmployeeId} FOR UPDATE");
            var start = item.WorkDate.ToDateTime(TimeOnly.MinValue);
            var end = start.AddDays(1);
            if (db.Appointments.Any(a => a.EmployeeId == item.EmployeeId && a.Status != "Отменено" && a.StartsAt >= start && a.StartsAt < end))
            {
                ErrorText.Text = "В этот день есть записи или завершённые посещения. Рабочий день нужен для их истории.";
                return;
            }
            db.WorkSchedules.Remove(item);
            db.SaveChanges();
            transaction.Commit();
            Session.WorkSchedule = null;
            Close();
        }
        catch { ErrorText.Text = "Не удалось удалить рабочий день. Проверьте подключение."; }
    }

    private void Back_Click(object? sender, RoutedEventArgs e) => Close();
}
