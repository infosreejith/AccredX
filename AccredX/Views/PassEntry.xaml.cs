using AccredX.ViewModels;

namespace AccredX.Views;

public partial class PassEntry : ContentPage
{
    public PassEntry()
    {
        InitializeComponent();
        BindingContext = IPlatformApplication.Current!.Services
            .GetRequiredService<PassEntryViewModel>();
    }
}
