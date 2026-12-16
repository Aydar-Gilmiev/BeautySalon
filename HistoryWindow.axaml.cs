using BeautySalon.Models;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.EntityFrameworkCore;

namespace BeautySalon;

public partial class HistoryWindow : Window
{
    public HistoryWindow()
    {
        InitializeComponent();
        if (Session.Client == null) return;
        ClientText.Text = "История: " + Session.Client.FullName;
        try
        {
            using var db = new ExamContext();
            HistoryList.ItemsSource = db.Appointments.Include(a => a.Employee).Include(a => a.Service)
                .Where(a => a.ClientId == Session.Client.Id).OrderByDescending(a => a.StartsAt).ToList();
        }
        catch { ErrorText.Text = "Не удалось загрузить историю. Проверьте подключение."; }
    }

    private void Back_Click(object? sender, RoutedEventArgs e) => Close();
}
