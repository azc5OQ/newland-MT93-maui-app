using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using TestProject.Views;
using Font = Microsoft.Maui.Font;

namespace TestProject;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        var currentTheme = Application.Current!.UserAppTheme;
        //ThemeSegmentedControl.SelectedIndex = currentTheme == AppTheme.Light ? 0 : 1;

        FlyoutItem flyoutItem = new() { Title = "Home" };
        ShellContent shellContent = new()
        {
            ContentTemplate = new DataTemplate(typeof(SplashScreenPage)), // Your page
            FlyoutItemIsVisible = false,
            Route = "SplashScreenPage"
        };

        flyoutItem.Items.Add(shellContent);
        this.Items.Add(flyoutItem);


        // Set the default page
        this.CurrentItem = flyoutItem; // Set to the FlyoutItem or directly to the ShellContent
    }


    public static async Task DisplaySnackbarAsync(string message)
    {
        CancellationTokenSource cancellationTokenSource = new();

        SnackbarOptions snackbarOptions = new()
        {
            BackgroundColor = Color.FromArgb("#FF3300"),
            TextColor = Colors.White,
            ActionButtonTextColor = Colors.Yellow,
            CornerRadius = new CornerRadius(0),
            Font = Font.SystemFontOfSize(18),
            ActionButtonFont = Font.SystemFontOfSize(14)
        };

        var snackbar = Snackbar.Make(message, visualOptions: snackbarOptions);

        await snackbar.Show(cancellationTokenSource.Token);
    }

    public static async Task DisplayToastAsync(string message)
    {
        // Toast is currently not working in MCT on Windows
        if (OperatingSystem.IsWindows())
            return;

        var toast = Toast.Make(message, textSize: 18);

        var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        await toast.Show(cts.Token);
    }

    private void SfSegmentedControl_SelectionChanged(object sender, Syncfusion.Maui.Toolkit.SegmentedControl.SelectionChangedEventArgs e)
    {
        Application.Current!.UserAppTheme = e.NewIndex == 0 ? AppTheme.Light : AppTheme.Dark;
    }
}
