using System.Windows.Input;
using InovasysMobile.Interfaces;
using InovasysMobile.Models;

namespace InovasysMobile.ViewModels;

public class EditUserViewModel : BaseViewModel, IQueryAttributable
{
    public ICommand SaveCommand { get; }

    private readonly IUserService userService;
    private int? userId;

    public EditUserViewModel(IUserService _userService)
    {
        userService = _userService;
        SaveCommand = new Command(async () => await OnSaveAsync());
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
            userId = null;
        }
    }

    private void LoadUser(UserModel user)
    {
        Title = "Edit User";
        userId = user.Id;
        Name = user.Name;
        Username = user.Username;
        Email = user.Email;
        Phone = user.Phone;
        IsActive = user.IsActive;
    }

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

    private async Task OnSaveAsync()
    {
        if (IsBusy)
            return;

        if (string.IsNullOrWhiteSpace(Name)
            || string.IsNullOrWhiteSpace(Username)
            || string.IsNullOrWhiteSpace(Email))
        {
            await Shell.Current.DisplayAlert(
                "Validation",
                "Name, Username and Email are required.",
                "OK");
            return;
        }

        try
        {
            IsBusy = true;

            if (userId.HasValue)
            {
                var updateUser = new UserModel
                {
                    Id = userId.Value,
                    Name = Name.Trim(),
                    Username = Username.Trim(),
                    Email = Email.Trim(),
                    Phone = Phone?.Trim() ?? string.Empty,
                    IsActive = IsActive
                };

                await userService.UpdateAsync(userId.Value, updateUser);
                await Shell.Current.GoToAsync("..");
            }
            else
            {
                var createUser = new CreateUserModel
                {
                    Name = Name.Trim(),
                    Username = Username.Trim(),
                    Email = Email.Trim(),
                    Phone = Phone?.Trim() ?? string.Empty,
                    IsActive = IsActive
                };

                var createdUser = await userService.CreateAsync(createUser);

                if (createdUser is null)
                {
                    await Shell.Current.DisplayAlert(
                        "Error",
                        "User could not be created.",
                        "OK");
                    return;
                }

                await Shell.Current.GoToAsync("..");
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert(
                "Error",
                $"An error occurred: {ex.Message}",
                "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }
}
