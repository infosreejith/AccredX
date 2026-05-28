using AccredX.Models;
using AccredX.ViewModels;

namespace AccredX.Views;

[QueryProperty(nameof(Status), "Status")]
public partial class UserListPage : ContentPage
{

	public string Status
	{
		set
		{
			ViewModel.Status = Uri.UnescapeDataString(value);
		}
	}

	UserListViewModel ViewModel => BindingContext as UserListViewModel;

	public UserListPage()
	{
		InitializeComponent();
		BindingContext = new UserListViewModel();
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		ViewModel.LoadUsers();
	}

	private async void OnUserClicked(object sender, EventArgs e)
	{
		if (sender is DevExpress.Maui.Core.DXButton btn &&
			btn.CommandParameter is Models.UserModel user)
		{
			await Shell.Current.GoToAsync(
				"profile",
				new Dictionary<string, object>
				{
				{ "User", user }
				});
		}
	}


	private async void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
	{
		if (sender is Grid grid &&
		grid.BindingContext is Models.UserModel user)
		{
			await Shell.Current.GoToAsync(
				"profile",
				new Dictionary<string, object>
				{
				{ "User", user }
				});
		}
	}


	private async void UserCollectionView_SelectionChanged(
		object sender,
		DevExpress.Maui.CollectionView.CollectionViewSelectionChangedEventArgs e)
	{
		if (e.SelectedItems == null || e.SelectedItems.Count == 0)
			return;

		var selectedUser = e.SelectedItems[0] as UserModel;
		if (selectedUser == null)
			return;

		await Shell.Current.GoToAsync(
			"profile",
			new Dictionary<string, object>
			{
			{ "User", selectedUser }
			});

		// IMPORTANT: allow tapping the same item again
		UserCollectionView.SelectedItem = null;
	}


}