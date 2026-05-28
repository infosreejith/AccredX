namespace AccredX.Views;

[QueryProperty(nameof(User), "User")]
public partial class ProfileDetailPage : ContentPage
{
	public ProfileDetailPage()
	{
		InitializeComponent();
	}


	Models.UserModel user;
	public Models.UserModel User
	{
		get => user;
		set
		{
			user = value;
			BindingContext = user;
		}
	}

}