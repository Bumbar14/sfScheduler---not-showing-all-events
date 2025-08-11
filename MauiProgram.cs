using Microsoft.Extensions.Logging;
using sfScheduler___not_showing_all_events.Features;
using sfScheduler___not_showing_all_events.PageModels;
using sfScheduler___not_showing_all_events.Pages;
using Syncfusion.Maui.Core.Hosting;

namespace sfScheduler___not_showing_all_events
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureSyncfusionCore()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });
            builder.Services.AddSingleton<INavigationService, NavigationService>();
            builder.Services.AddTransient<WelcomePageModel, WelcomePageModel>();
            builder.Services.AddTransient<CalendarPageModel, CalendarPageModel>();

            builder.Services.AddTransient<WelcomePage, WelcomePage>();
            builder.Services.AddTransient<CalendarPage, CalendarPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
