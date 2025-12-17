using InovasysMobile.ViewModels;

namespace InovasysMobile.Views;

public partial class LoginPage : ContentPage
{
	public LoginPage()
	{
		InitializeComponent();
        BindingContext = new LoginViewModel();
		BindingContext = new UsersViewModel();
    }
}