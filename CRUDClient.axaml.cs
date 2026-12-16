using BeautySalon.Models;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace BeautySalon;

public partial class CRUDClient : Window
{
    bool IsEditMode;

    public CRUDClient()
    {
        InitializeComponent();
        IsEditMode = Session.Client != null;
        DeleteButton.IsVisible = IsEditMode;
        if (IsEditMode)
        {
            FullNameBox.Text = Session.Client!.FullName;
            PhoneBox.Text = Session.Client!.Phone;
            NotesBox.Text = Session.Client!.Notes;
        }
    }

    private void Save_Click(object? sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(FullNameBox.Text) || string.IsNullOrWhiteSpace(PhoneBox.Text))
        {
            ErrorText.Text = "Заполните обязательные поля.";
            return;
        }
        if (FullNameBox.Text!.Trim().Length > 150 || PhoneBox.Text!.Trim().Length > 30)
        {
            ErrorText.Text = "Проверьте длину полей: ФИО и названия до 150 символов, телефон до 30.";
            return;
        }
        try
        {
            using var db = new ExamContext();
            var item = IsEditMode ? db.Clients.Find(Session.Client!.Id) : new Client();
            if (item == null)
            {
                ErrorText.Text = "Запись больше не найдена. Откройте список заново.";
                return;
            }
            item.FullName = FullNameBox.Text?.Trim() ?? "";
            item.Phone = PhoneBox.Text?.Trim() ?? "";
            item.Notes = NotesBox.Text?.Trim() ?? "";
            if (!IsEditMode)
                db.Clients.Add(item);
            db.SaveChanges();
            Session.Client = null;
            Close();
        }
        catch
        {
            ErrorText.Text = "Не удалось сохранить данные. Проверьте поля и подключение к базе.";
        }
    }

    private async void Delete_Click(object? sender, RoutedEventArgs e)
    {
        if (Session.Client == null)
            return;
        if (!await new ConfirmWindow("Удалить клиента? Действие нельзя отменить. Связанные с посещениями данные защищены от удаления.").ShowDialog<bool>(this))
            return;
        try
        {
            using var db = new ExamContext();
            var item = db.Clients.Find(Session.Client!.Id);
            if (item == null)
                return;
            db.Clients.Remove(item);
            db.SaveChanges();
            Session.Client = null;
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
