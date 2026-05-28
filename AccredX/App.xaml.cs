using AccredX.Views;

namespace AccredX;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        // Restore the user's saved theme preference
        var savedTheme = Preferences.Get("AppTheme", "Light");
        UserAppTheme = savedTheme switch
        {
            "Dark"   => AppTheme.Dark,
            "System" => AppTheme.Unspecified,
            _        => AppTheme.Light,
        };

        MainPage = new AppShell();
    }

    // protected override Window CreateWindow(IActivationState? activationState)
    // {
    //     return new Window(new AppShell());
    // }
}