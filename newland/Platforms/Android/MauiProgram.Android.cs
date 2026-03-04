using TestProject.Services;
using TestProject.Platforms.Android.Services;

namespace TestProject;

public static partial class MauiProgram
{
    static partial void RegisterPlatformServices(IServiceCollection services)
    {
        services.AddSingleton<INewlandScannerControlService, NewlandScannerControl>();
    }
}