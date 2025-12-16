using MyMiniTnb.Services;

namespace MyMiniTnb;

public partial class AppShell : Shell
{
    private readonly IAuthService _auth;

    public AppShell(IAuthService auth)
    {
        InitializeComponent();
        _auth = auth;
        
        Routing.RegisterRoute("billdetails", typeof(MyMiniTnb.Pages.BillDetailsPage));

        // Auto-route based on auth state
        MainThread.BeginInvokeOnMainThread(async () =>
        {
            if (await _auth.IsLoggedInAsync())
                await GoToAsync("//home");
            else
                await GoToAsync("//login");
        });
    }
}

