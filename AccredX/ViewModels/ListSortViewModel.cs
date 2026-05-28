using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DevExpress.Maui.Core;

namespace AccredX.ViewModels;

public partial class ListSortViewModel : ObservableObject {

    [ObservableProperty]
    private IEnumerable<ProductItem> items;

    [ObservableProperty]
    private string? sortFieldName;

    [ObservableProperty]
    private DataSortOrder sortOrder;

    [ObservableProperty]
    private bool isRatingChecked;

    [ObservableProperty]
    private bool isPopularChecked;

    [ObservableProperty]
    private bool isChiperChecked;

    [ObservableProperty]
    private bool isHigherChecked;


    public ListSortViewModel() {
        var data = new[] {
            "Chai", "Mozzarella di Giovanni", "Longlife Tofu", "Mascarpone Fabioli", "Chocolade", "Camembert Pierrot"
        };
        IsRatingChecked = true;
        Items = Enumerable.Range(0, data.Length).Select(i => new ProductItem {
            Name = data[i],
            Price = Random.Shared.Next(10, 100),
            UnitsSold = Random.Shared.Next(1, 1000),
            Raiting = Random.Shared.NextDouble() * 4.0 + 1.0
        }).ToList();
    }

    [RelayCommand]
    private async Task HandleActionAsync(ProductItem item) {
        await Shell.Current.DisplayAlert(item.Name, "Action executed", "OK");
    }

    partial void OnIsRatingCheckedChanged(bool value) {
        if (value) {
            SortFieldName = nameof(ProductItem.Raiting);
            SortOrder = DataSortOrder.Descending;
        }
    }
    partial void OnIsChiperCheckedChanged(bool value) {
        if (value) {
            SortFieldName = nameof(ProductItem.Price);
            SortOrder = DataSortOrder.Ascending;
        }
    }
    partial void OnIsHigherCheckedChanged(bool value) {
        if (value) {
            SortFieldName = nameof(ProductItem.Price);
            SortOrder = DataSortOrder.Descending;
        }
    }
    partial void OnIsPopularCheckedChanged(bool value) {
        if (value) {
            SortFieldName = nameof(ProductItem.UnitsSold);
            SortOrder = DataSortOrder.Descending;
        }
    }
}

public class ProductItem {
    public string? Name { get; set; }
    public int Price { get; set; }
    public int UnitsSold { get; set; }
    public double Raiting { get; set; }
}