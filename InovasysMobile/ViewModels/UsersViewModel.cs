using InovasysMobile.Interfaces;
using InovasysMobile.Models;
using InovasysMobile.Views;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace InovasysMobile.ViewModels;

public partial class UsersViewModel : BaseViewModel
{
    public ObservableCollection<UserModel> Users { get; }

    private readonly IUserService userService;

    public ICommand AddUserCommand { get; }
    public ICommand UserSelectedCommand { get; }
    public UsersViewModel(IUserService _userService)
    {
        userService = _userService;
        Title = "Users";
        Users = new ObservableCollection<UserModel>();
        AddUserCommand = new Command(OnAddUser);
        UserSelectedCommand = new Command<UserModel>(OnUserSelected);
    }

    public async Task LoadUsersAsync()
    {
        if (IsBusy)
            return;
        try
        {
            if (IsBusy)
            {
                IsBusy = true;
                Users.Clear();

                var users = await userService.GetAllAsync();
                foreach (var user in users)
                    Users.Add(user);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
        
    }
    private async void OnUserSelected(UserModel user)
    {
        if (user == null)
            return;

        await Shell.Current.GoToAsync(
            nameof(EditUserPage),
            new Dictionary<string, object>
            {
            { "User", user }
            });
    }

    private async void OnAddUser()
    {
        await Shell.Current.GoToAsync(nameof(EditUserPage));
    }

}
