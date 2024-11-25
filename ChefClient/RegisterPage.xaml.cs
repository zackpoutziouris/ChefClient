namespace ChefClient;

public partial class RegisterPage : ContentPage
{
	public RegisterPage()
	{
		InitializeComponent();
	}

	private void registerButton_Clicked(object sender, EventArgs e)
	{
        string inputUsername = usernameEntry.Text;
        string inputPassword = passwordEntry.Text;
    }
}