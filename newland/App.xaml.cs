using System.Diagnostics;
using System.Globalization;
using TestProject.Views;

namespace TestProject;

public partial class App : Application
{

    public App()
    {
        InitializeComponent();
        
        RegisterRoutes();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }

    void RegisterRoutes()
    {
        Routing.RegisterRoute(nameof(SplashScreenPage), typeof(SplashScreenPage));

        //Routing.RegisterRoute(nameof(LoginWithCameraPage), typeof(LoginWithCameraPage));
        //Routing.RegisterRoute(nameof(LoginWithScannerPage), typeof(LoginWithScannerPage));
        //Routing.RegisterRoute(nameof(CameraScanPage), typeof(CameraScanPage));
        //Routing.RegisterRoute(nameof(MainMenuPage), typeof(MainMenuPage));
        //Routing.RegisterRoute(nameof(DeliveryNoteSelectPage), typeof(DeliveryNoteSelectPage));
        //Routing.RegisterRoute(nameof(CheckItemsSearchPage), typeof(CheckItemsSearchPage));
        //Routing.RegisterRoute(nameof(ItemDetailPage), typeof(ItemDetailPage));
        //Routing.RegisterRoute(nameof(SettingsPage), typeof(SettingsPage));
        //Routing.RegisterRoute(nameof(AboutPage), typeof(AboutPage));
    }
}