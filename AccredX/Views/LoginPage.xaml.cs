using AccredX.ViewModels;

namespace AccredX.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
        BindingContext = IPlatformApplication.Current!.Services
            .GetRequiredService<LoginViewModel>();
    }
}
