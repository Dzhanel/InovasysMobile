using InovasysMobile.Interfaces;
using InovasysMobile.Services;
using InovasysMobile.ViewModels;
using InovasysMobile.Views;
using Microsoft.Extensions.Logging;

namespace InovasysMobile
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

            string baseHost = "https://10.0.2.2:7123"; //for android emulator
            builder.Services.AddHttpClient<IUserService, UserService>(client =>
            {
                client.BaseAddress = new Uri($"{baseHost}/api/");
            })
#if DEBUG
            .ConfigurePrimaryHttpMessageHandler(() =>
            {
                return new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
                };
            })
#endif
            ;

            builder.Services.AddSingleton<UsersPage>();
            builder.Services.AddTransient<EditUserPage>();

            builder.Services.AddSingleton<UsersViewModel>();
            builder.Services.AddTransient<EditUserViewModel>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
