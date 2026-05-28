using System.Diagnostics;
using System.Windows.Input;
using AccredX.Domain.Data;
using AccredX.Domain.Services;
using AccredX.Views;

namespace AccredX.ViewModels;

public class LoginViewModel : BaseViewModel
{
    readonly IAuthService      _authService;
    readonly IBiometricService _biometricService;

    // ── Bindable properties ───────────────────────────────────────────────

    string _username = string.Empty;
    public string Username
    {
        get => _username;
        set => SetProperty(ref _username, value);
    }

    string _password = string.Empty;
    public string Password
    {
        get => _password;
        set => SetProperty(ref _password, value);
    }

    string? _errorMessage;
    public string? ErrorMessage
    {
        get => _errorMessage;
        set
        {
            if (SetProperty(ref _errorMessage, value))
                OnPropertyChanged(nameof(HasError));
        }
    }

    public bool HasError => !string.IsNullOrEmpty(_errorMessage);

    bool _isLoading;
    public bool IsLoading
    {
        get => _isLoading;
        set
        {
            if (SetProperty(ref _isLoading, value))
                OnPropertyChanged(nameof(IsNotLoading));
        }
    }
    public bool IsNotLoading => !_isLoading;

    /// <summary>True when biometric is enabled in settings AND device supports it.</summary>
    bool _showBiometric;
    public bool ShowBiometric
    {
        get => _showBiometric;
        private set => SetProperty(ref _showBiometric, value);
    }

    /// <summary>Label shown on the biometric button (Face ID / Fingerprint).</summary>
    string _biometricLabel = "Use Biometrics";
    public string BiometricLabel
    {
        get => _biometricLabel;
        private set => SetProperty(ref _biometricLabel, value);
    }

    // ── Commands ──────────────────────────────────────────────────────────

    public ICommand LoginCommand            { get; }
    public ICommand BiometricLoginCommand   { get; }
    public ICommand NavigateToSignupCommand { get; }
    public ICommand NavigateToResetPasswordCommand { get; }

    // ── Constructor ───────────────────────────────────────────────────────

    public LoginViewModel(IAuthService authService, IBiometricService biometricService)
    {
        _authService       = authService;
        _biometricService  = biometricService;

        LoginCommand = new Command(
            execute:    async () => await DoLoginAsync(),
            canExecute: ()    => !_isLoading);

        BiometricLoginCommand = new Command(
            execute:    async () => await DoBiometricLoginAsync(),
            canExecute: ()    => !_isLoading && _showBiometric);

        NavigateToSignupCommand = new Command(async () =>
            await Shell.Current.GoToAsync(nameof(RegisterAccountPage)));

        NavigateToResetPasswordCommand = new Command(async () =>
            await Shell.Current.GoToAsync(nameof(ResetPasswordPage)));

        // Check biometric availability asynchronously after construction
        _ = CheckBiometricAsync();
    }

    // ── Biometric availability check ──────────────────────────────────────

    async Task CheckBiometricAsync()
    {
        try
        {
            bool prefEnabled = Preferences.Get("BiometricEnabled", false);
            if (!prefEnabled) return;

            bool available = await _biometricService.IsAvailableAsync();
            if (!available) return;

            // Determine platform label
            BiometricLabel = DeviceInfo.Platform == DevicePlatform.iOS
                ? "Use Face ID"
                : "Use Fingerprint";

            ShowBiometric = true;
            ((Command)BiometricLoginCommand).ChangeCanExecute();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[LoginViewModel] Biometric check error: {ex.Message}");
        }
    }

    // ── Login flows ───────────────────────────────────────────────────────

    async Task DoLoginAsync()
    {
        ErrorMessage = null;
        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Please enter your username and password.";
            return;
        }

        IsLoading = true;
        ((Command)LoginCommand).ChangeCanExecute();
        ((Command)BiometricLoginCommand).ChangeCanExecute();

        try
        {
            var result = await _authService.LoginAsync(
                new LoginRequest(Username.Trim(), Password),
                CancellationToken.None);

            if (result.Success)
                await ApplyLoginAsync(result);
            else
                ErrorMessage = result.ErrorMessage ?? "Login failed. Please try again.";
        }
        catch (Exception ex)
        {
            ErrorMessage = "An unexpected error occurred. Please try again.";
            Debug.WriteLine($"[LoginViewModel] Login error: {ex}");
        }
        finally
        {
            IsLoading = false;
            ((Command)LoginCommand).ChangeCanExecute();
            ((Command)BiometricLoginCommand).ChangeCanExecute();
        }
    }

    async Task DoBiometricLoginAsync()
    {
        ErrorMessage = null;
        IsLoading    = true;
        ((Command)LoginCommand).ChangeCanExecute();
        ((Command)BiometricLoginCommand).ChangeCanExecute();

        try
        {
            bool authenticated = await _biometricService.AuthenticateAsync(
                "Log in to AccredX");

            if (!authenticated)
            {
                ErrorMessage = "Biometric authentication failed. Please use your password.";
                return;
            }

            // Re-use the stored token / role from the last successful password login
            var token = await SecureStorage.GetAsync("AuthToken");
            var role  = Preferences.Get("UserRole", string.Empty);

            if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(role))
            {
                ErrorMessage = "Session expired. Please log in with your password first.";
                return;
            }

            await NavigateToRoleAsync(role);
        }
        catch (Exception ex)
        {
            ErrorMessage = "Biometric authentication error. Please use your password.";
            Debug.WriteLine($"[LoginViewModel] Biometric login error: {ex}");
        }
        finally
        {
            IsLoading = false;
            ((Command)LoginCommand).ChangeCanExecute();
            ((Command)BiometricLoginCommand).ChangeCanExecute();
        }
    }

    // ── Shared helpers ────────────────────────────────────────────────────

    async Task ApplyLoginAsync(LoginResult result)
    {
        var role = result.Role ?? "User";
        Preferences.Set("UserRole", role);

        if (!string.IsNullOrWhiteSpace(result.Token))
        {
            try { await SecureStorage.SetAsync("AuthToken", result.Token); }
            catch (Exception ex) { Debug.WriteLine($"[LoginViewModel] SecureStorage error: {ex.Message}"); }
        }

        await NavigateToRoleAsync(role);
    }

    async Task NavigateToRoleAsync(string role)
    {
        var rootPage = Application.Current?.Windows.Count > 0
            ? Application.Current.Windows[0].Page : null;
        if (rootPage is AppShell shell) shell.ApplyRole(role);

        await Shell.Current.GoToAsync(role == "Admin" ? "//admindashboard" : "//dashboard");
    }
}
