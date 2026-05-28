namespace AccredX.Views;

public partial class ResetPasswordPage : ContentPage
{
	public ResetPasswordPage()
	{
		InitializeComponent();
	}
	private async void OnResetPasswordClicked(object sender, EventArgs e)
	{
		var email = txtEmail.Text;

		if (string.IsNullOrWhiteSpace(email))
		{
			await DisplayAlertAsync("Required", "Please enter your email address.", "OK");
			return;
		}

		// TODO: Call API to send reset email

		await DisplayAlertAsync(
			"Reset Link Sent",
			"Please check your email for password reset instructions.",
			"OK");

		// await Shell.Current.GoToAsync("..");
		// Navigate to OTP page and pass email
		// await Shell.Current.GoToAsync(
		// 	$"{nameof(VerifyResetCodePage)}?email={Uri.EscapeDataString(email)}");
		// Navigate to OTP page and pass email
		await Shell.Current.GoToAsync(
			nameof(VerifyResetCodePage));
	}

	private async void OnBackToLoginClicked(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("..");
	}
}