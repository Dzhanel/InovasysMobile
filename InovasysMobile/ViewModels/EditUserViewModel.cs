using System.Windows.Input;
using InovasysMobile.Models;

namespace InovasysMobile.ViewModels;

public class EditUserViewModel : BaseViewModel, IQueryAttributable
{
    public ICommand SaveCommand { get; }

    public EditUserViewModel()
    {
        SaveCommand = new Command(OnSave);
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("User", out var value) &&
            value is UserModel user)
        {
            LoadUser(user);
        }
        else
        {
            Title = "Add User";
        }
    }

    private void LoadUser(UserModel user)
    {
        Title = "Edit User";
        Name = user.Name;
        Username = user.Username;
        Email = user.Email;
        Phone = user.Phone;
        IsActive = user.IsActive;
    }

    // 🔽 PROPERTIES (MVVM CORRECT)

    private string name = string.Empty;
    public string Name
    {
        get => name;
        set => SetProperty(ref name, value);
    }

    private string username = string.Empty;
    public string Username
    {
        get => username;
        set => SetProperty(ref username, value);
    }

    private string email = string.Empty;
    public string Email
    {
        get => email;
        set => SetProperty(ref email, value);
    }

    private string phone = string.Empty;
    public string Phone
    {
        get => phone;
        set => SetProperty(ref phone, value);
    }

    private bool isActive;
    public bool IsActive
    {
        get => isActive;
        set => SetProperty(ref isActive, value);
    }

    private void OnSave()
    {
        // TODO: Save logic
        Shell.Current.GoToAsync(".."); // back to Users
    }
}
