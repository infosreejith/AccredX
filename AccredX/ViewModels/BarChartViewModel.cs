using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace AccredX.ViewModels;

public partial class BarChartViewModel : ObservableObject {
    [ObservableProperty]
    ObservableCollection<CountryYearRevenue> revenueData = new();

    [ObservableProperty]
    List<LegendItemInfo> mainLegendItems;

    [ObservableProperty]
    List<decimal>? extendedLegendItems;

    [ObservableProperty]
    int seriesCount;

    [ObservableProperty]
    string? selectedCountry;

    string[] countries = ["USA", "UK", "Germany", "Japan", "FAustralia"];

    public BarChartViewModel() {
        GenerateData();
        var groupedData = RevenueData.GroupBy(r => r.Year);
        MainLegendItems = groupedData
            .Select(g => new LegendItemInfo(g.Key, g.Sum(item => item.Revenue)))
            .ToList();
        SeriesCount = groupedData.Count();

    }
    void GenerateData() {
        Random rnd = new Random();
        for (int year = DateTime.Now.Year - 2; year < DateTime.Now.Year; year++) {
            for (int countryIndex = 0; countryIndex < countries.Length; countryIndex++) {
                RevenueData.Add(new CountryYearRevenue(countries[countryIndex], year, rnd.Next(50000, 90000)));
            }
        }
    }
    partial void OnSelectedCountryChanged(string? value) {
        if (value == null)
            ExtendedLegendItems = null;
        else {
            ExtendedLegendItems = RevenueData
                .Where(r => r.Country == SelectedCountry)
                .OrderBy(item => item.Year)
                .Select(item => item.Revenue)
                .ToList();
        }
    }
}

public class LegendItemInfo(int year, decimal value) {
    public int Year { get; private set; } = year;
    public decimal Value { get; private set; } = value;
}
public class CountryYearRevenue(string country, int year, decimal revenue) {
    public string Country { get; private set; } = country;
    public int Year { get; private set; } = year;
    public decimal Revenue { get; set; } = revenue;

}
