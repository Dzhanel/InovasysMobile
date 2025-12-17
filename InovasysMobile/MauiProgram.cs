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

            builder.Services.AddSingleton<UsersPage>();
            builder.Services.AddTransient<EditUserPage>();

            // 🟢 VIEWMODELS
            builder.Services.AddSingleton<UsersViewModel>();
            builder.Services.AddTransient<EditUserViewModel>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
