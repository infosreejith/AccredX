using System;
using System.Windows.Input;

namespace AccredX.ViewModels;

public class ShellViewModel
{
    public ICommand OpenNotificationsCommand { get; }

    public ShellViewModel()
    {
        OpenNotificationsCommand = new Command(async () =>
        {
            await Shell.Current.GoToAsync("notifications");
        });
    }
}

