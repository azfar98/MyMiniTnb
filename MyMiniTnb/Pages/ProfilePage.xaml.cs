using MyMiniTnb.Services;

namespace MyMiniTnb.Pages;

public partial class ProfilePage : ContentPage
{
    private readonly IAuthService _auth;

    public ProfilePage(IAuthService auth)
    {
        InitializeComponent();
        _auth = auth;
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        await _auth.LogoutAsync();
        await Shell.Current.GoToAsync("//login");
    }
}
