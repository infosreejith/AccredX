using AccredX.Domain.Services;

namespace AccredX.Views;

public partial class AccountPage : ContentPage
{
    readonly IBiometricService _biometricService;

    public AccountPage()
    {
        InitializeComponent();

        _biometricService = IPlatformApplication.Current!.Services
            .GetRequiredService<IBiometricService>();

        // Restore theme radio buttons
        var saved = Preferences.Get("AppTheme", "Light");
        LightRadio.IsChecked  = saved == "Light";
        DarkRadio.IsChecked   = saved == "Dark";
        SystemRadio.IsChecked = saved == "System";

        // Restore biometric toggle (suppress Toggled event during init)
        BiometricSwitch.Toggled -= OnBiometricToggled;
        BiometricSwitch.IsToggled = Preferences.Get("BiometricEnabled", false);
        BiometricSwitch.Toggled += OnBiometricToggled;

        // Update sub-label to reflect platform
        BiometricRowSubLabel.Text = DeviceInfo.Platform == DevicePlatform.iOS
            ? "Face ID / Touch ID"
            : "Fingerprint / Face Unlock";

        // Check if biometrics are actually available on this device
        _ = RefreshBiometricAvailabilityAsync();
    }

    async Task RefreshBiometricAvailabilityAsync()
    {
        bool available = await _biometricService.IsAvailableAsync();
        BiometricSwitch.IsEnabled   = available;
        BiometricRowLabel.TextColor = Color.FromArgb(available ? "#111827" : "#9CA3AF");
        if (!available)
        {
            BiometricSwitch.IsToggled = false;
            Preferences.Set("BiometricEnabled", false);
            BiometricRowSubLabel.Text = "Not available on this device";
        }
    }

    // ── Biometric ────────────────────────────────────────────

    private async void OnBiometricToggled(object sender, ToggledEventArgs e)
    {
        if (e.Value)
        {
            // Confirm by authenticating once before enabling
            bool ok = await _biometricService.AuthenticateAsync(
                "Authenticate to enable biometric login");
            if (!ok)
            {
                // Revert the switch without re-firing the event
                BiometricSwitch.Toggled -= OnBiometricToggled;
                BiometricSwitch.IsToggled = false;
                BiometricSwitch.Toggled += OnBiometricToggled;
                await DisplayAlertAsync("Failed", "Biometric confirmation failed. Biometric login not enabled.", "OK");
                return;
            }
        }

        Preferences.Set("BiometricEnabled", e.Value);
    }

    // ── Appearance ───────────────────────────────────────────

    // Row tap (label area) — manually checks the radio and applies the theme.
    private void OnLightThemeTapped(object sender, EventArgs e)  => ApplyTheme(AppTheme.Light,       "Light");
    private void OnDarkThemeTapped(object sender, EventArgs e)   => ApplyTheme(AppTheme.Dark,        "Dark");
    private void OnSystemThemeTapped(object sender, EventArgs e) => ApplyTheme(AppTheme.Unspecified, "System");

    // RadioButton direct tap — fires when the radio dot itself is tapped.
    // Guard on e.Value so we only act when a button becomes checked (not when
    // the previously-selected one becomes unchecked).
    private void OnLightRadioCheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (e.Value) ApplyTheme(AppTheme.Light, "Light");
    }

    private void OnDarkRadioCheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (e.Value) ApplyTheme(AppTheme.Dark, "Dark");
    }

    private void OnSystemRadioCheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (e.Value) ApplyTheme(AppTheme.Unspecified, "System");
    }

    private void ApplyTheme(AppTheme theme, string key)
    {
        Application.Current!.UserAppTheme = theme;
        Preferences.Set("AppTheme", key);
        // Keep radio state in sync (idempotent when called from CheckedChanged).
        LightRadio.IsChecked  = key == "Light";
        DarkRadio.IsChecked   = key == "Dark";
        SystemRadio.IsChecked = key == "System";
    }

    // ── Settings ─────────────────────────────────────────────

    private async void OnChangePasswordTapped(object sender, EventArgs e)
    {
        await DisplayAlertAsync(
            "Change Password",
            "Navigate to Change Password screen",
            "OK");
    }

    private async void OnPrivacyTapped(object sender, EventArgs e)
    {
        await DisplayAlertAsync(
            "Privacy Policy",
            "Open Privacy Policy page",
            "OK");
    }

    // ── Logout ───────────────────────────────────────────────

    private async void OnLogoutTapped(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlertAsync(
            "Logout",
            "Are you sure you want to logout?",
            "Yes",
            "Cancel");

        if (!confirm)
            return;

        Preferences.Clear();
        Application.Current!.MainPage = new AppShell();
    }
}