using CommunityToolkit.Mvvm.Messaging.Messages;

namespace TestProject.Models;


/// <summary>
/// Trieda s naskenovanou hodnotou.
/// </summary>
public class ScannedBarcodesMessage : ValueChangedMessage<ScannedBarcode[]>
{
    /// <summary>
    /// Vráti alebo nastaví príznak spracovania správy.
    /// </summary>
    public bool Handled { get; set; }

    public ScannedBarcodesMessage(ScannedBarcode[] value) : base(value)
    {
    }
}
