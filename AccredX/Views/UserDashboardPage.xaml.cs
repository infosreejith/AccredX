using AccredX.ViewModels;

namespace AccredX.Views;

public partial class UserDashboardPage : ContentPage
{
	public UserDashboardPage()
	{
		InitializeComponent();
		BindingContext = new DashboardViewModel();
	}

	private async void DXButton_Clicked(object sender, EventArgs e)
	{
		// await DisplayAlertAsync("OK", "DXButton clicked", "Close");

		await Shell.Current.GoToAsync("userlist");
	}



	private async void OnTileTapped(object sender, TappedEventArgs e)
	{
		await DisplayAlertAsync("OK", "Tile Clicked", "Close");

		var status = e.Parameter?.ToString();

		await Shell.Current.GoToAsync(
			nameof(UserListPage),
			new Dictionary<string, object>
			{
			{ "Status", status }
			});
	}

}