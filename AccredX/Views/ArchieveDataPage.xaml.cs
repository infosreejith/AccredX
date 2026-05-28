using AccredX.ViewModels;

namespace AccredX.Views;

public partial class ArchieveDataPage : ContentPage
{
	ViewModels.UserListViewModel ViewModel => BindingContext as ViewModels.UserListViewModel;
	public ArchieveDataPage()
	{
		InitializeComponent();
		BindingContext = new UserListViewModel();
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		ViewModel.LoadUsers();
	}
}