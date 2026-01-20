using MauiCrashTest.UI.Views;
using MauiCrashTest.ViewModels;
using Microsoft.Extensions.Logging;

namespace MauiCrashTest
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

            builder.Services.AddSingleton<FrontPageView>();
            builder.Services.AddSingleton<FrontPageViewModel>();

            return builder.Build();
        }
    }
}
