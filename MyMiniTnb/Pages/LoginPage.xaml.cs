using MyMiniTnb.Models;
using MyMiniTnb.Services;

namespace MyMiniTnb.Pages;

public partial class LoginPage : ContentPage
{
    private readonly IAuthService _auth;

    public LoginPage(IAuthService auth)
    {
        InitializeComponent();
        _auth = auth;
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        ErrorLabel.IsVisible = false;

        var email = EmailEntry.Text?.Trim();
        var password = PasswordEntry.Text;

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            ErrorLabel.Text = "Please enter email and password.";
            ErrorLabel.IsVisible = true;
            return;
        }

        var result = await _auth.LoginAsync(new LoginRequest(email, password));

        if (result.Success)
        {
            await Shell.Current.GoToAsync("//home");
        }
        else
        {
            ErrorLabel.Text = result.Message ?? "Login failed.";
            ErrorLabel.IsVisible = true;
        }
    }
}

