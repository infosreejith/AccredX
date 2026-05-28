using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AccredX.ViewModels;

public partial class DetailForm5ViewModel : ObservableObject {

    [ObservableProperty]
    private string address = "CA, Riverbank";

    [ObservableProperty]
    private int roomCount = 4;

    [ObservableProperty]
    private int guestCount = 3;

    [ObservableProperty]
    private DateTime checkInDate = DateTime.Now;

    [ObservableProperty]
    private DateTime checkOutDate;

    [ObservableProperty]
    private int nightCount = 2;

    [ObservableProperty]
    private double oneNightPrice = 33.51;

    [ObservableProperty]
    private double serviceFee = 4.32;

    [ObservableProperty]
    private double price;
 
    [ObservableProperty]
    private double totalPrice;

    public DetailForm5ViewModel() {
        Price = OneNightPrice * NightCount;
        TotalPrice = Price + ServiceFee;
        CheckOutDate = CheckInDate.AddDays(NightCount);
    }


    [RelayCommand]
    private async Task HandleActionAsync() {
        await Shell.Current.DisplayAlert("Action", "Action executed", "OK");
    }
}