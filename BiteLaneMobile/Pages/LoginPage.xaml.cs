using BiteLaneMobile.Services;

namespace BiteLaneMobile.Pages;

public partial class LoginPage : ContentPage
{
    private readonly ApiService _api;

    public LoginPage(ApiService api)
    {
        InitializeComponent();
        _api = api;
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        var email = EmailEntry.Text?.Trim();
        var password = PasswordEntry.Text;

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            ShowError("Please enter your email and password.");
            return;
        }

        LoginButton.IsEnabled = false;
        LoginButton.Text = "Signing in...";
        ErrorLabel.IsVisible = false;

        var (success, message) = await _api.LoginAsync(email, password);

        if (success)
        {
            await Shell.Current.GoToAsync("//OrdersPage");
        }
        else
        {
            ShowError(message);
            LoginButton.IsEnabled = true;
            LoginButton.Text = "Sign In";
        }
    }

    private void ShowError(string msg)
    {
        ErrorLabel.Text = msg;
        ErrorLabel.IsVisible = true;
    }
}
