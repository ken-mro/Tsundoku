using CommunityToolkit.Maui;
using Maui.RevenueCat.InAppBilling;
using Microsoft.Extensions.Logging;
using Tsundoku.Repository;
using Tsundoku.ViewModels;
using Tsundoku.Views;
using ZXing.Net.Maui.Controls;

namespace Tsundoku
{
    public static class MauiProgram
    {
        public static string SharedData { get; set; } = string.Empty;

        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    fonts.AddFont("craftmincho.otf", "craftmincho");
                })
                .UseBarcodeReader();

#if IOS
            builder.ConfigureMauiHandlers(handlers =>
                handlers.AddHandler<Shell, BottomTabBarShellRenderer>());
#endif

            builder.Services.AddRevenueCatBilling();

            builder.Services.AddSingleton(Preferences.Default);
            builder.Services.AddSingleton<SettingsPreferences>();

            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddSingleton<MainPageViewModel>();

            builder.Services.AddSingleton<RegisterPageView>();
            builder.Services.AddSingleton<RegisterPageViewModel>();

            builder.Services.AddSingleton<CertificatePageView>();
            builder.Services.AddSingleton<CertificatePageViewModel>();

            builder.Services.AddSingleton<SettingsPageView>();
            builder.Services.AddSingleton<SettingsPageViewModel>();

            builder.Services.AddTransient<CameraPageView>();
            builder.Services.AddTransient<CameraPageViewModel>();

            builder.Services.AddSingleton<IBookInfoRepository, BookInfoRepository>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
