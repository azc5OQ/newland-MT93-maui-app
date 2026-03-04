

using CommunityToolkit.Mvvm.Messaging;
using System.Diagnostics;
using TestProject.Models;
using TestProject.Services;
using TestProject.Helpers;

namespace TestProject.Views;


[XamlCompilation(XamlCompilationOptions.Compile)]
public partial class SplashScreenPage : ContentPage, IRecipient<ScannedBarcodesMessage>
{
    public SplashScreenPage()
    {
        InitializeComponent();
    }

    protected override void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
    }


    protected override void OnAppearing()
    {
        base.OnAppearing();
        WeakReferenceMessenger.Default.Register<ScannedBarcodesMessage>(this);

    }


    protected override void OnDisappearing()
    {
        base.OnDisappearing();
    }

    private void EnableScannerButtonOnClick(object sender, EventArgs e)
    {
        try
        {
            INewlandScannerControlService newlandScannerControl = MauiProgram.Services!.GetRequiredService<INewlandScannerControlService>();
            newlandScannerControl.EnableScanning();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex.Message);
        }
    }

    private void DisableScannerButtonOnClick(object sender, EventArgs e)
    {
        try
        {
            INewlandScannerControlService newlandScannerControl = MauiProgram.Services!.GetRequiredService<INewlandScannerControlService>();
            newlandScannerControl.DisableScanning();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex.Message);
        }
    }

    async void IRecipient<ScannedBarcodesMessage>.Receive(ScannedBarcodesMessage message)
    {
        if (message.Value[0].BarcodeType == "DATAMATRIX")
        {
            DataMatrixCode dataMatrixCode = DataMatrixCode.ParseDataMatrix(message.Value[0].Text ?? "");
            if (dataMatrixCode.IsParsed)
            {
                this.label1.Text = dataMatrixCode.Ean;
            }

        }
        Debug.WriteLine("got here");
    }
}