using BeautySalon.Models;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Input;
using Microsoft.EntityFrameworkCore;

namespace BeautySalon;

public partial class Appointments : UserControl
{
    List<Appointment> appointments = new();

    public Appointments()
    {
        InitializeComponent();
        StatusBox.ItemsSource = new[] { "Все статусы", "Ожидает", "Подтверждено", "Завершено", "Отменено" };
        StatusBox.SelectedIndex = 0;
        DateBox.SelectedDate = DateTime.Today;
        LoadAppointments();
    }

    private void LoadAppointments()
    {
        try
        {
            using var db = new ExamContext();
            appointments = db.Appointments.Include(a => a.Client).Include(a => a.Employee).Include(a => a.Service)
                .OrderByDescending(a => a.StartsAt).ThenByDescending(a => a.Id).ToList();
            int employeeId = (EmployeeBox.SelectedItem as Employee)?.Id ?? 0;
            var employees = db.Employees.ToList();
            employees.Insert(0, new Employee { Id = 0, FullName = "Все мастера" });
            EmployeeBox.ItemsSource = employees;
            EmployeeBox.SelectedItem = employees.FirstOrDefault(e => e.Id == employeeId) ?? employees[0];
            FilterAppointments();
            ErrorText.Text = "";
        }
        catch { ErrorText.Text = "Не удалось загрузить записи. Проверьте подключение."; }
    }

    private void FilterAppointments()
    {
        if (AppointmentsList == null) return;
        var search = SearchBox.Text?.Trim() ?? "";
        int employeeId = (EmployeeBox.SelectedItem as Employee)?.Id ?? 0;
        var status = StatusBox.SelectedItem as string;
        var rows = appointments.Where(a => a.Client.FullName.Contains(search, StringComparison.OrdinalIgnoreCase)
            && (employeeId == 0 || a.EmployeeId == employeeId)
            && (status == null || status == "Все статусы" || a.Status == status)
            && (AllDatesBox.IsChecked == true || DateBox.SelectedDate != null && a.StartsAt.Date == DateBox.SelectedDate.Value.Date)).ToList();
        AppointmentsList.ItemsSource = rows;
    }

    private async void Add_Click(object? sender, RoutedEventArgs e)
    {
        Session.Appointment = null;
        await new CRUDAppointment().ShowDialog((Window)TopLevel.GetTopLevel(this)!);
        LoadAppointments();
    }

    private async void Edit_Click(object? sender, RoutedEventArgs e)
    {
        if (AppointmentsList.SelectedItem is not Appointment selected)
        {
            ErrorText.Text = "Выберите запись.";
            return;
        }
        Session.Appointment = selected;
        await new CRUDAppointment().ShowDialog((Window)TopLevel.GetTopLevel(this)!);
        LoadAppointments();
    }

    private void Search_Changed(object? sender, TextChangedEventArgs e) => FilterAppointments();
    private void Filter_Changed(object? sender, SelectionChangedEventArgs e) => FilterAppointments();
    private void Date_Changed(object? sender, SelectionChangedEventArgs e) => FilterAppointments();
    private void AllDates_Changed(object? sender, RoutedEventArgs e)
    {
        if (DateBox != null) DateBox.IsEnabled = AllDatesBox.IsChecked != true;
        FilterAppointments();
    }
    private void AppointmentsList_DoubleTapped(object? sender, TappedEventArgs e) => Edit_Click(sender, new RoutedEventArgs());
    private void Refresh_Click(object? sender, RoutedEventArgs e) => LoadAppointments();
}
