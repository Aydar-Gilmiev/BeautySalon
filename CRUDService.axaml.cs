using BeautySalon.Models;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace BeautySalon;

public partial class CRUDService : Window
{
    bool IsEditMode;

    public CRUDService()
    {
        InitializeComponent();
        IsEditMode = Session.Service != null;
        DeleteButton.IsVisible = IsEditMode;
        if (IsEditMode)
        {
            NameBox.Text = Session.Service!.Name;
            DescriptionBox.Text = Session.Service!.Description;
            PriceBox.Text = Session.Service!.Price.ToString();
            DurationMinutesBox.Text = Session.Service!.DurationMinutes.ToString();
        }
    }

    private void Save_Click(object? sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameBox.Text))
        {
            ErrorText.Text = "Заполните обязательные поля.";
            return;
        }
        if (NameBox.Text!.Trim().Length > 150)
        {
            ErrorText.Text = "Проверьте длину полей: ФИО и названия до 150 символов, телефон до 30.";
            return;
        }
        if ((!decimal.TryParse(PriceBox.Text, out var price)
            && !decimal.TryParse(PriceBox.Text, System.Globalization.NumberStyles.AllowDecimalPoint | System.Globalization.NumberStyles.AllowLeadingSign,
                System.Globalization.CultureInfo.InvariantCulture, out price))
            || price < 0 || price > 9999999999.99m || decimal.Round(price, 2) != price
            || !int.TryParse(DurationMinutesBox.Text, out var duration) || duration < 1 || duration > 1440)
        {
            ErrorText.Text = "Укажите неотрицательную цену с двумя знаками после запятой и длительность от 1 до 1440 минут.";
            return;
        }
        try
        {
            using var db = new ExamContext();
            var item = IsEditMode ? db.Services.Find(Session.Service!.Id) : new Service();
            if (item == null)
            {
                ErrorText.Text = "Запись больше не найдена. Откройте список заново.";
                return;
            }
            item.Name = NameBox.Text?.Trim() ?? "";
            item.Description = DescriptionBox.Text?.Trim() ?? "";
            item.Price = price;
            item.DurationMinutes = duration;
            if (!IsEditMode)
                db.Services.Add(item);
            db.SaveChanges();
            Session.Service = null;
            Close();
        }
        catch
        {
            ErrorText.Text = "Не удалось сохранить данные. Проверьте поля и подключение к базе.";
        }
    }

    private async void Delete_Click(object? sender, RoutedEventArgs e)
    {
        if (Session.Service == null)
            return;
        if (!await new ConfirmWindow("Удалить услугу? Действие нельзя отменить. Связанные с посещениями данные защищены от удаления.").ShowDialog<bool>(this))
            return;
        try
        {
            using var db = new ExamContext();
            var item = db.Services.Find(Session.Service!.Id);
            if (item == null)
                return;
            db.Services.Remove(item);
            db.SaveChanges();
            Session.Service = null;
            Close();
        }
        catch (DbUpdateException error) when (error.InnerException is PostgresException { SqlState: "23503" or "23001" })
        {
            ErrorText.Text = "Запись используется в расписании или истории посещений. Удалять её нельзя.";
        }
        catch
        {
            ErrorText.Text = "Не удалось удалить запись. Проверьте подключение.";
        }
    }

    private void Back_Click(object? sender, RoutedEventArgs e) => Close();
}
