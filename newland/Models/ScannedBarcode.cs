
using Newtonsoft.Json;

namespace TestProject.Models;

public class ScannedBarcode
{


    [JsonProperty("BarcodeType", Required = Required.Always)]
    public String? BarcodeType { get; set; }

    [JsonProperty("Text", Required = Required.Always)]
    public String? Text { get; set; }


    public ScannedBarcode()
    {
        this.BarcodeType = String.Empty;
        this.Text = String.Empty;
    }

    public ScannedBarcode(String barcodeType, String text)
    {
        this.BarcodeType = barcodeType;
        this.Text = text;
    }
}