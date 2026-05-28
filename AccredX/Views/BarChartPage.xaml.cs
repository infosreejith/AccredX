using DevExpress.Maui.Charts;
using DevExpress.Maui.Mvvm;
using System.ComponentModel;
using System.Globalization;

namespace AccredX.Views;

public partial class BarChartPage : ContentPage {
    public BarChartPage() {
        InitializeComponent();
    }
}

public class LabelTextFormatter : IAxisLabelTextFormatter {
    public string Format(object value) {
        return $"{((double)value) / 1000}K";
    }
}
public class ChartGroupSelectionBehavior : Behavior<ChartView> {
    ChartView? Chart;
    string? argumentName;
    PropertyDescriptor? argumentPropertyDescriptor;

    public static readonly BindableProperty SeriesCountProperty = BindableProperty.Create(nameof(SeriesCount), typeof(int), typeof(ChartGroupSelectionBehavior), 1);
    public static readonly BindableProperty SelectedArgumentProperty = BindableProperty.Create(nameof(SelectedArgument), typeof(object), typeof(ChartGroupSelectionBehavior));


    public object? SelectedArgument {
        get { return (string)GetValue(SelectedArgumentProperty); }
        set { SetValue(SelectedArgumentProperty, value); }
    }
    public int SeriesCount {
        get { return (int)GetValue(SeriesCountProperty); }
        set { SetValue(SeriesCountProperty, value); }
    }

    PropertyDescriptor? GetArgumentTypeDescriptor(object dataObject) {
        if (argumentName == null)
            return null;
        if (argumentPropertyDescriptor == null)
            argumentPropertyDescriptor = TypeDescriptor.GetProperties(dataObject)[argumentName];
        return argumentPropertyDescriptor;
    }
    protected override void OnAttachedTo(BindableObject bindable) {
        base.OnAttachedTo(bindable);
        Chart = (ChartView)bindable;
        this.BindingContext = Chart.BindingContext;
        Chart.SelectionChanged += OnSelectionChanged;
        argumentName = Chart.SeriesDataTemplate.ArgumentDataMember;
    }
    protected override void OnDetachingFrom(ChartView bindable) {
        base.OnDetachingFrom(bindable);
        if (Chart != null)
            Chart.SelectionChanged -= OnSelectionChanged;
    }
    bool lockSelection;
    private void OnSelectionChanged(object sender, DevExpress.Maui.Charts.SelectionChangedEventArgs e) {
        if (lockSelection)
            return;
        lockSelection = true;
        if (e.Action == SelectionAction.Add && e.SelectedObjects.Count > 0) {
            DataSourceKey selectedKey = (DataSourceKey)e.SelectedObjects[0];
            Chart?.SelectedItems.
                Cast<DataSourceKey>().
                GroupBy(item => item.Index).
                ForEach(group => SetGroupSelection(group.Key, false));
            SetGroupSelection(selectedKey.Index, true);
            SelectedArgument = GetArgumentTypeDescriptor(selectedKey.DataObject)?.GetValue(selectedKey.DataObject);

        } else if (e.Action == SelectionAction.Remove && e.DeselectedObjects.Count > 0) {
            DataSourceKey deselectedKey = (DataSourceKey)e.DeselectedObjects[0];
            SetGroupSelection(deselectedKey.Index, false);
            SelectedArgument = null;
        }
        lockSelection = false;
    }
    void SetGroupSelection(int groupIndex, bool isSelected) {
        for (int seriesIndex = 0; seriesIndex < SeriesCount; seriesIndex++) {
            Chart?.SetSelected(seriesIndex, groupIndex, isSelected);
        }
    }
}
public class BarColorConverter : IValueConverter {
    Color[] colors = [Color.FromArgb("#FBCB61"), Color.FromArgb("#A55AB9"), Color.FromArgb("#E3583B")];

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) {
        if (value == null)
            return Colors.Black;
        int year = (int)value;
        return colors[DateTime.Now.Year - year - 1];
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) {
        return value;
    }
}