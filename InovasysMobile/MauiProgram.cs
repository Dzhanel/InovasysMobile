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
            builder.Services.AddSingleton<HttpClient>();
            builder.Services.AddSingleton<IUserService, UserService>();
            builder.Services.AddSingleton<UsersPage>();
            builder.Services.AddTransient<EditUserPage>();
            builder.Services.AddHttpClient<IUserService, UserService>(client =>
            {
                client.BaseAddress = new Uri("http://10.0.2.2:7123/api/");
            });

            builder.Services.AddSingleton<UsersViewModel>();
            builder.Services.AddTransient<EditUserViewModel>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
