namespace AccredX.Views;

public partial class Dashboard : ContentPage
{
	public Dashboard()
	{
		InitializeComponent();
	}
	  private async void AnalyticsItemClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Clicked", "Navigate to a detail view here", "OK");
    }
}