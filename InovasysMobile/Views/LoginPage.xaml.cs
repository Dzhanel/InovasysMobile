using InovasysMobile.Interfaces;
using InovasysMobile.ViewModels;

namespace InovasysMobile.Views;

public partial class LoginPage : ContentPage
{
	//private readonly IUserService userService;
    public LoginPage()
	{
		//this.userService = _userService;
        InitializeComponent();
        BindingContext = new LoginViewModel();
		//BindingContext = new UsersViewModel(this.userService);
    }
}