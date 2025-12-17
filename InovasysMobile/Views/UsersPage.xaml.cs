using InovasysMobile.ViewModels;
using System.Threading.Tasks;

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

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        UsersCollectionView.SelectedItem = null;
        await viewModel.LoadUsersAsync();
    }
}