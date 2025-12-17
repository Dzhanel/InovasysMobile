using InovasysMobile.ViewModels;

namespace InovasysMobile.Views;

public partial class UsersPage : ContentPage
{
    private readonly UsersViewModel viewModel;
	public UsersPage(UsersViewModel _viewModel)
	{
		InitializeComponent();
        BindingContext = _viewModel;
        viewModel = _viewModel;

    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        UsersCollectionView.SelectedItem = null;
        _ = viewModel.LoadUsersAsync();
    }
}