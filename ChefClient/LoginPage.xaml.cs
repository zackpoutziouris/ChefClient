namespace ChefClient;

public partial class LoginPage : ContentPage
{
	public LoginPage()
	{
		InitializeComponent();
	}

    private void loginButton_Clicked(object sender, EventArgs e)
    {
        string inputUsername = usernameEntry.Text;
        string inputPassword = passwordEntry.Text;
    }

    private async void onRegisterTapped(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new RegisterPage());
    }
}