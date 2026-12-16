using BeautySalon.Models;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Input;
using Microsoft.EntityFrameworkCore;

namespace BeautySalon;

public partial class Schedule : UserControl
{
    public Schedule()
    {
        InitializeComponent();
        LoadSchedule();
    }

    private void LoadSchedule()
    {
        try
        {
            using var db = new ExamContext();
            ScheduleList.ItemsSource = db.WorkSchedules.Include(w => w.Employee)
                .OrderByDescending(w => w.WorkDate).ThenBy(w => w.Employee.FullName).ToList();
            ErrorText.Text = "";
        }
        catch { ErrorText.Text = "Не удалось загрузить расписание. Проверьте подключение."; }
    }

    private async void Add_Click(object? sender, RoutedEventArgs e)
    {
        Session.WorkSchedule = null;
        await new CRUDWorkSchedule().ShowDialog((Window)TopLevel.GetTopLevel(this)!);
        LoadSchedule();
    }

    private async void Edit_Click(object? sender, RoutedEventArgs e)
    {
        if (ScheduleList.SelectedItem is not WorkSchedule selected)
        {
            ErrorText.Text = "Выберите рабочий день.";
            return;
        }
        Session.WorkSchedule = selected;
        await new CRUDWorkSchedule().ShowDialog((Window)TopLevel.GetTopLevel(this)!);
        LoadSchedule();
    }

    private void ScheduleList_DoubleTapped(object? sender, TappedEventArgs e) => Edit_Click(sender, new RoutedEventArgs());
    private void Refresh_Click(object? sender, RoutedEventArgs e) => LoadSchedule();
}
