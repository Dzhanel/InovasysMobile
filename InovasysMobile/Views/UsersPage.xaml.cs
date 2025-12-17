using InovasysMobile.ViewModels;

namespace InovasysMobile.Views;

public partial class UsersPage : ContentPage
{
	public UsersPage(UsersViewModel viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        UsersCollectionView.SelectedItem = null;
    }
}