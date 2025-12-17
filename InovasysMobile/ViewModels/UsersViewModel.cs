using System.Collections.ObjectModel;
using System.Windows.Input;
using InovasysMobile.Models;
using InovasysMobile.Views;

namespace InovasysMobile.ViewModels;

public class UsersViewModel : BaseViewModel
{
    public ObservableCollection<UserModel> Users { get; }

    public ICommand AddUserCommand { get; }
    public ICommand UserSelectedCommand { get; }
    public UsersViewModel()
    {
        Title = "Users";
        AddUserCommand = new Command(OnAddUser);
        UserSelectedCommand = new Command<UserModel>(OnUserSelected);
        
        Users = new ObservableCollection<UserModel>
        {
            new() {
                Name = "John Doe",
                Username = "jdoe",
                Email = "john@demo.com",
                Phone = "123-456",
                IsActive = true
            },
            new() {
                Name = "Jane Smith",
                Username = "jsmith",
                Email = "jane@demo.com",
                Phone = "987-654",
                IsActive = false
            }
        };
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
