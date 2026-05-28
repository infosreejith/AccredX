namespace AccredX.Views;

public partial class VerifyResetCodePage : ContentPage
{


	public string MaskedEmail { get; set; } = "contact@dscode...com";

	public VerifyResetCodePage()
	{
		InitializeComponent();
		BindingContext = this;
	}

	private void OnOtpTextChanged(object sender, TextChangedEventArgs e)
	{
		if (sender is not Entry entry || string.IsNullOrEmpty(e.NewTextValue))
			return;

		if (e.NewTextValue.Length > 1)
			entry.Text = e.NewTextValue[^1].ToString();

		if (entry == Otp1) Otp2.Focus();
		else if (entry == Otp2) Otp3.Focus();
		else if (entry == Otp3) Otp4.Focus();
		else if (entry == Otp4) Otp4.Unfocus();
	}

	private async void OnVerifyClicked(object sender, EventArgs e)
	{
		var code = $"{Otp1.Text}{Otp2.Text}{Otp3.Text}{Otp4.Text}";

		if (code.Length < 4)
		{
			await DisplayAlertAsync("Invalid Code", "Please enter the complete 4-digit code.", "OK");
			return;
		}

		// TODO: verify OTP with API

		await DisplayAlertAsync("Success", "Code verified successfully.", "OK");
		// Navigate to Set New Password page
	}

	private async void OnBackToLoginClicked(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("..");
	}

	private async void OnBackTapped(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("..");
	}

	private async void OnResendTapped(object sender, EventArgs e)
	{
		await DisplayAlertAsync("Resent", "Verification code has been resent.", "OK");
	}
}