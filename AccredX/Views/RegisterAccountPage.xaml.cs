namespace AccredX.Views;

public partial class RegisterAccountPage : ContentPage
{
	public RegisterAccountPage()
	{
		InitializeComponent();
	}
	private async void OnBackToLoginClicked(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("..");
	}

}