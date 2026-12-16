using BeautySalon.Models;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Input;

namespace BeautySalon;

public partial class Services : UserControl
{

    public Services()
    {
        InitializeComponent();
        LoadData();
    }

    private void LoadData()
    {
        try
        {
            using var db = new ExamContext();
            ItemsList.ItemsSource = db.Services.ToList();
            ErrorText.Text = "";
        }
        catch { ErrorText.Text = "Не удалось загрузить список. Проверьте подключение."; }
    }

    private async void Add_Click(object? sender, RoutedEventArgs e)
    {
        Session.Service = null;
        var window = new CRUDService();
        await window.ShowDialog((Window)TopLevel.GetTopLevel(this)!);
        LoadData();
    }

    private async void Edit_Click(object? sender, RoutedEventArgs e)
    {
        if (ItemsList.SelectedItem is not Service selected)
        {
            ErrorText.Text = "Выберите запись в списке.";
            return;
        }
        Session.Service = selected;
        var window = new CRUDService();
        await window.ShowDialog((Window)TopLevel.GetTopLevel(this)!);
        LoadData();
    }

    private void ItemsList_DoubleTapped(object? sender, TappedEventArgs e) => Edit_Click(sender, new RoutedEventArgs());
    private void Refresh_Click(object? sender, RoutedEventArgs e) => LoadData();

}
