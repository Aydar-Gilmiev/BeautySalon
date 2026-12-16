using Avalonia.Controls;
using Avalonia.Interactivity;

namespace BeautySalon;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        MainControl.Content = new Appointments();
    }

    private void Appointments_Click(object? sender, RoutedEventArgs e)
    {
        MainControl.Content = new Appointments();
    }

    private void Clients_Click(object? sender, RoutedEventArgs e)
    {
        MainControl.Content = new Clients();
    }

    private void Employees_Click(object? sender, RoutedEventArgs e)
    {
        MainControl.Content = new Employees();
    }

    private void Services_Click(object? sender, RoutedEventArgs e)
    {
        MainControl.Content = new Services();
    }

    private void Schedule_Click(object? sender, RoutedEventArgs e)
    {
        MainControl.Content = new Schedule();
    }

    private void Reports_Click(object? sender, RoutedEventArgs e)
    {
        MainControl.Content = new Reports();
    }
}
