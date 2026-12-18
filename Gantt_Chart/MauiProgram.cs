using Microsoft.Extensions.Logging;
using ProjectFlow.ViewModels;
using ProjectFlow.Views;
using Syncfusion.Maui.Core.Hosting;

namespace ProjectFlow;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        // The key is read from the environment so it never lives in source control.
        var licenseKey = Environment.GetEnvironmentVariable("SYNCFUSION_LICENSE_KEY");
        if (!string.IsNullOrWhiteSpace(licenseKey))
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(licenseKey);

        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureSyncfusionCore()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddSingleton<ProjectDataService>();
        builder.Services.AddSingleton<ProjectViewModel>();
        builder.Services.AddSingleton<MainPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}