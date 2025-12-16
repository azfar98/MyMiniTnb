using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Http;
using MyMiniTnb.Services;
using MyMiniTnb.Pages;
using MyMiniTnb.ViewModels;

namespace MyMiniTnb
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // Register auth & API services
            builder.Services.AddSingleton<IAuthService, AuthService>();
            
            builder.Services.AddHttpClient<IApiClient, ApiClient>(client =>
            {
                client.BaseAddress = new Uri("https://api.example.com/");
                client.Timeout = TimeSpan.FromSeconds(30);
            });

            // Register billing service
            builder.Services.AddSingleton<IBillingService, MockBillingService>();

            // Register ViewModels
            builder.Services.AddTransient<HomeViewModel>();

            // Register Pages
            builder.Services.AddSingleton<AppShell>();
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<HomePage>();
            builder.Services.AddTransient<BillDetailsPage>();
            builder.Services.AddTransient<ProfilePage>();

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
