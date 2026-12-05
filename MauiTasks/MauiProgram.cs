using Microsoft.Extensions.Logging;
using MauiTasks.Services;
using MauiTasks.ViewModels;
using MauiTasks.Views;

namespace MauiTasks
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

#if DEBUG
            builder.Logging.AddDebug();
#endif

            // HTTP clients for TskManager API
            builder.Services.AddHttpClient<AuthService>(client =>
            {
                client.BaseAddress = new Uri("https://localhost:7234");
            });

            builder.Services.AddHttpClient<TaskApiService>(client =>
            {
                client.BaseAddress = new Uri("https://localhost:7234");
            });

            // Local services
            builder.Services.AddSingleton<DatabaseService>();

            // ViewModels
            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<TasksViewModel>();

            // Views
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<TasksPage>();

            return builder.Build();
        }
    }
}
