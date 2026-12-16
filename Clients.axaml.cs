using BeautySalon.Models;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Input;

namespace BeautySalon;

public partial class Clients : UserControl
{
    List<Client> clients = new();

    public Clients()
    {
        InitializeComponent();
        SortBox.ItemsSource = new[] { "Без сортировки", "ФИО: А–Я", "ФИО: Я–А" };
        SortBox.SelectedIndex = 0;
        LoadData();
    }

    private void LoadData()
    {
        try
        {
            using var db = new ExamContext();
            clients = db.Clients.ToList();
            FilterClients();
            ErrorText.Text = "";
        }
        catch { ErrorText.Text = "Не удалось загрузить список. Проверьте подключение."; }
    }

    private async void Add_Click(object? sender, RoutedEventArgs e)
    {
        Session.Client = null;
        var window = new CRUDClient();
        await window.ShowDialog((Window)TopLevel.GetTopLevel(this)!);
        LoadData();
    }

    private async void Edit_Click(object? sender, RoutedEventArgs e)
    {
        if (ItemsList.SelectedItem is not Client selected)
        {
            ErrorText.Text = "Выберите запись в списке.";
            return;
        }
        Session.Client = selected;
        var window = new CRUDClient();
        await window.ShowDialog((Window)TopLevel.GetTopLevel(this)!);
        LoadData();
    }

    private void ItemsList_DoubleTapped(object? sender, TappedEventArgs e) => Edit_Click(sender, new RoutedEventArgs());
    private void Refresh_Click(object? sender, RoutedEventArgs e) => LoadData();

    private void FilterClients()
    {
        if (ItemsList == null) return;
        var search = SearchBox.Text?.Trim() ?? "";
        var result = clients.Where(c => c.FullName.Contains(search, StringComparison.OrdinalIgnoreCase)
            || c.Phone.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();
        if (SortBox.SelectedIndex > 0)
        {
            for (int i = 1; i < result.Count; i++)
            {
                var item = result[i];
                int j = i - 1;
                while (j >= 0)
                {
                    int comparison = StringComparer.CurrentCultureIgnoreCase.Compare(result[j].FullName, item.FullName);
                    if (SortBox.SelectedIndex == 1 ? comparison <= 0 : comparison >= 0) break;
                    result[j + 1] = result[j];
                    j--;
                }
                result[j + 1] = item;
            }
        }
        ItemsList.ItemsSource = result;
    }

    private void Search_Changed(object? sender, TextChangedEventArgs e) => FilterClients();
    private void Sort_Changed(object? sender, SelectionChangedEventArgs e) => FilterClients();

    private async void History_Click(object? sender, RoutedEventArgs e)
    {
        if (ItemsList.SelectedItem is not Client selected)
        {
            ErrorText.Text = "Выберите клиента.";
            return;
        }
        Session.Client = selected;
        await new HistoryWindow().ShowDialog((Window)TopLevel.GetTopLevel(this)!);
    }

}
