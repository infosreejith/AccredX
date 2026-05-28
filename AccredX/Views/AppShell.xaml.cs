using AccredX.ViewModels;

namespace AccredX.Views;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        BindingContext = new ShellViewModel();

        // Routes
        Routing.RegisterRoute("userlist", typeof(UserListPage));
        Routing.RegisterRoute("profile", typeof(ProfileDetailPage));
        Routing.RegisterRoute("admindashboard", typeof(Dashboard));
        Routing.RegisterRoute("dashboard", typeof(UserDashboardPage));
        Routing.RegisterRoute("passentry", typeof(PassEntry));
        Routing.RegisterRoute("passreplace", typeof(AccreditationReplacementPage));
        Routing.RegisterRoute("archivedata", typeof(ArchieveDataPage));
        Routing.RegisterRoute("notifications", typeof(NotificationsPage));
        Routing.RegisterRoute(nameof(RegisterAccountPage), typeof(RegisterAccountPage));
        Routing.RegisterRoute(nameof(ResetPasswordPage), typeof(ResetPasswordPage));
        Routing.RegisterRoute(nameof(VerifyResetCodePage), typeof(VerifyResetCodePage));
    }

    public void ApplyRole(string role)
    {
        UserTabs.IsVisible = role == "User";
        AdminTabs.IsVisible = role == "Admin";
    }
}

