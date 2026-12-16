using BeautySalon.Models;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.EntityFrameworkCore;

namespace BeautySalon;

public partial class Reports : UserControl
{
    public Reports()
    {
        InitializeComponent();
        FromBox.SelectedDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        ToBox.SelectedDate = DateTime.Today;
    }

    private void Create_Click(object? sender, RoutedEventArgs e)
    {
        if (FromBox.SelectedDate == null || ToBox.SelectedDate == null || FromBox.SelectedDate > ToBox.SelectedDate)
        {
            ErrorText.Text = "Выберите правильное начало и конец периода.";
            return;
        }
        try
        {
            using var db = new ExamContext();
            using var transaction = db.Database.BeginTransaction(System.Data.IsolationLevel.RepeatableRead);
            var start = DateTime.SpecifyKind(FromBox.SelectedDate.Value.Date, DateTimeKind.Unspecified);
            var end = DateTime.SpecifyKind(ToBox.SelectedDate.Value.Date.AddDays(1), DateTimeKind.Unspecified);
            var appointments = db.Appointments.Where(a => a.StartsAt >= start && a.StartsAt < end).ToList();
            var completed = appointments.Where(a => a.Status == "Завершено").ToList();
            decimal revenue = completed.Sum(a => a.Price);
            var rows = db.Services.ToList().Select(s => new
            {
                ServiceName = s.Name,
                Visits = completed.Count(a => a.ServiceId == s.Id),
                Revenue = completed.Where(a => a.ServiceId == s.Id).Sum(a => a.Price)
            }).OrderByDescending(s => s.Visits).ThenBy(s => s.ServiceName).ToList();
            SummaryText.Text = $"Количество посещений: {completed.Count}\nВыручка: {revenue:N2} ₽";
            ReportList.ItemsSource = rows;
            transaction.Commit();
            ErrorText.Text = "";
        }
        catch
        {
            ReportList.ItemsSource = null;
            SummaryText.Text = "Отчёт не сформирован.";
            ErrorText.Text = "Не удалось сформировать отчёт. Проверьте подключение и период.";
        }
    }

    private void Period_Changed(object? sender, SelectionChangedEventArgs e)
    {
        if (SummaryText == null) return;
        SummaryText.Text = "Период изменён. Сформируйте отчёт заново.";
        ReportList.ItemsSource = null;
    }
}
