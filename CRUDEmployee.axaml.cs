using BeautySalon.Models;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace BeautySalon;

public partial class CRUDEmployee : Window
{
    bool IsEditMode;

    public CRUDEmployee()
    {
        InitializeComponent();
        IsEditMode = Session.Employee != null;
        DeleteButton.IsVisible = IsEditMode;
        if (IsEditMode)
        {
            FullNameBox.Text = Session.Employee!.FullName;
            SpecializationBox.Text = Session.Employee!.Specialization;
            PhoneBox.Text = Session.Employee!.Phone;
        }
    }

    private void Save_Click(object? sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(FullNameBox.Text) || string.IsNullOrWhiteSpace(SpecializationBox.Text) || string.IsNullOrWhiteSpace(PhoneBox.Text))
        {
            ErrorText.Text = "Заполните обязательные поля.";
            return;
        }
        if (FullNameBox.Text!.Trim().Length > 150 || SpecializationBox.Text!.Trim().Length > 150 || PhoneBox.Text!.Trim().Length > 30)
        {
            ErrorText.Text = "Проверьте длину полей: ФИО и названия до 150 символов, телефон до 30.";
            return;
        }
        try
        {
            using var db = new ExamContext();
            var item = IsEditMode ? db.Employees.Find(Session.Employee!.Id) : new Employee();
            if (item == null)
            {
                ErrorText.Text = "Запись больше не найдена. Откройте список заново.";
                return;
            }
            item.FullName = FullNameBox.Text?.Trim() ?? "";
            item.Specialization = SpecializationBox.Text?.Trim() ?? "";
            item.Phone = PhoneBox.Text?.Trim() ?? "";
            if (!IsEditMode)
                db.Employees.Add(item);
            db.SaveChanges();
            Session.Employee = null;
            Close();
        }
        catch
        {
            ErrorText.Text = "Не удалось сохранить данные. Проверьте поля и подключение к базе.";
        }
    }

    private async void Delete_Click(object? sender, RoutedEventArgs e)
    {
        if (Session.Employee == null)
            return;
        if (!await new ConfirmWindow("Удалить мастера? Действие нельзя отменить. Связанные с посещениями данные защищены от удаления.").ShowDialog<bool>(this))
            return;
        try
        {
            using var db = new ExamContext();
            var item = db.Employees.Find(Session.Employee!.Id);
            if (item == null)
                return;
            db.Employees.Remove(item);
            db.SaveChanges();
            Session.Employee = null;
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
