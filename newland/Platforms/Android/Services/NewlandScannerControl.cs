using Android.Content;
using CommunityToolkit.Mvvm.Messaging;
using TestProject.Models;
using TestProject.Services;

namespace TestProject.Platforms.Android.Services;


public class NewLandBroadcastReceiver : BroadcastReceiver
{


    public string BarcodeIdToString(int barcodeId) => barcodeId switch
    {
        0 => "ZASETUP",
        1 => "SETUP128",
        2 => "CODE128",
        3 => "UCCEAN128",
        4 => "AIM128",
        5 => "GS1_128",
        6 => "ISBT128",
        7 => "EAN8",
        8 => "EAN13",
        9 => "UPCE",
        10 => "UPCA",
        11 => "ISBN",
        12 => "ISSN",
        13 => "CODE39",
        14 => "CODE93",
        15 => "93I",
        16 => "CODABAR",
        17 => "ITF",
        18 => "ITF6",
        19 => "ITF14",
        20 => "DPLEITCODE",
        21 => "DPIDENTCODE",
        22 => "CHNPOST25",
        23 => "STANDARD25",     // or "IATA25" – you have duplicate 23!
        24 => "MATRIX25",
        25 => "INDUSTRIAL25",
        26 => "COOP25",
        27 => "CODE11",
        28 => "MSIPLESSEY",
        29 => "PLESSEY",
        30 => "RSS14",
        31 => "RSSLIMITED",
        32 => "RSSEXPANDED",
        33 => "TELEPEN",
        34 => "CHANNELCODE",
        35 => "CODE32",
        36 => "CODEZ",
        37 => "CODABLOCKF",
        38 => "CODABLOCKA",
        39 => "CODE49",
        40 => "CODE16K",
        41 => "HIBC128",
        42 => "HIBC39",
        43 => "RSSFAMILY",
        44 => "TriopticCODE39",
        45 => "UPC_E1",

        256 => "PDF417",
        257 => "MICROPDF",
        258 => "QRCODE",
        259 => "MICROQR",
        260 => "AZTEC",
        261 => "DATAMATRIX",
        262 => "MAXICODE",
        263 => "CSCODE",
        264 => "GRIDMATRIX",
        265 => "EARMARK",
        266 => "VERICODE",
        267 => "CCA",
        268 => "CCB",
        269 => "CCC",
        270 => "COMPOSITE",
        271 => "HIBCAZT",
        272 => "HIBCDM",
        273 => "HIBCMICROPDF",
        274 => "HIBCQR",

        512 => "POSTNET",
        513 => "ONECODE",
        514 => "RM4SCC",
        515 => "PLANET",
        516 => "KIX",
        517 => "APCUSTOM",
        518 => "APREDIRECT",
        519 => "APREPLYPAID",
        520 => "APROUTING",

        768 => "NUMOCRB",
        769 => "PASSPORT",
        770 => "TD1",

        2048 => "PRIVATE",
        2049 => "ZZCODE",
        65535 => "UNKNOWN",

        _ => $"UNKNOWN({barcodeId})"
    };

    public override void OnReceive(Context? context, Intent? intent)
    {
        Console.WriteLine("RECEIVED");

        if (intent.GetStringExtra("SCAN_STATE") == "ok")
        {

            int barcodeType = intent.GetIntExtra("SCAN_BARCODE_TYPE", -1); // -1:unknown
            String? barcode = intent.GetStringExtra("SCAN_BARCODE1");

            if (barcode == null)
            {
                return;
            }


            ScannedBarcode[] scannedBarcodes = new ScannedBarcode[1];
            scannedBarcodes[0] = new ScannedBarcode();
            scannedBarcodes[0].Text = intent.GetStringExtra("SCAN_BARCODE1");
            scannedBarcodes[0].BarcodeType = BarcodeIdToString(intent.GetIntExtra("SCAN_BARCODE_TYPE", 65535));

            ScannedBarcodesMessage message = new ScannedBarcodesMessage(scannedBarcodes);
            WeakReferenceMessenger.Default.Send(message);
        }

    }
}


public class NewlandScannerControl : INewlandScannerControlService
{
    private bool _isInitialized = false;

    public void Init()
    {

        if (MainActivity.AndroidAppContextStatic != null)
        {
            IntentFilter? filter = new IntentFilter("nlscan.action.SCANNER_RESULT");

            NewLandBroadcastReceiver broadcastReceiver = new NewLandBroadcastReceiver();
            MainActivity.AndroidAppContextStatic.RegisterReceiver(broadcastReceiver, filter, ReceiverFlags.Exported);
            this._isInitialized = true;
        }
    }

    public void EnableScanning()
    {
        if (!this._isInitialized)
        {
            this.Init();
        }
        Intent? intent = new Intent("ACTION_BAR_SCANCFG");
        intent.PutExtra("EXTRA_SCAN_POWER", 1);
        intent.PutExtra("EXTRA_SCAN_MODE", 3);
        MainActivity.AndroidAppContextStatic.SendBroadcast(intent);
    }

    public void DisableScanning()
    {
        if (!this._isInitialized)
        {
            this.Init();
        }
        Intent? intent = new Intent("ACTION_BAR_SCANCFG");
        intent.PutExtra("EXTRA_SCAN_POWER", 0);
        intent.PutExtra("EXTRA_SCAN_MODE", 3);
        MainActivity.AndroidAppContextStatic.SendBroadcast(intent);

    }
}