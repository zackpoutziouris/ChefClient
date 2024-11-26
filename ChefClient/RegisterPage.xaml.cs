namespace ChefClient;

public partial class RegisterPage : ContentPage
{
	public RegisterPage()
	{
		InitializeComponent();
	}

    private async void RegisterButton_Clicked(object sender, EventArgs e)
	{
        string inputUsername = usernameEntry.Text;
        string inputPassword = passwordEntry.Text;

        var user = new User
        {
            Username = usernameEntry.Text,
            Password = PasswordManager.HashPassword(passwordEntry.Text)
        };

        var result = await DatabaseManager.SaveUser(user);
        if (result > 0)
        {
            await DisplayAlert("Success", "Registration complete!", "OK");
        }
        else
        {
            await DisplayAlert("Failure", "Registration was unsuccessful", "OK");
        }
    }
}