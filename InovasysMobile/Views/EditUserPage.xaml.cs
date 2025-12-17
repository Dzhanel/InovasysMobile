using InovasysMobile.ViewModels;

namespace InovasysMobile.Views;

public partial class EditUserPage : ContentPage
{
	public EditUserPage(EditUserViewModel viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }
}