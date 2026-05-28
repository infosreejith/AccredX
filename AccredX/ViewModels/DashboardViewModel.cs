using System;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AccredX.ViewModels;

public class DashboardViewModel : ObservableObject
{
    public ICommand ApplyPassCommand { get; }
    public ICommand ReplacePassCommand { get; }
    public ICommand ArchiveCommand { get; }

    public DashboardViewModel()
    {
        ApplyPassCommand = new Command(async () =>
        {
            // Navigate to Apply Pass page
            await Shell.Current.GoToAsync("passentry");
        });

        ReplacePassCommand = new Command(async () =>
        {
            // Navigate to Replace Pass page
            await Shell.Current.GoToAsync("passreplace");
        });

        ArchiveCommand = new Command(async () =>
        {
            // Navigate to Archive Search page
            await Shell.Current.GoToAsync("archivedata");
        });
    }

}
