namespace TestProject.Helpers;


public class DataMatrixCode
{
    public String SerialNumber { get; set; } = String.Empty;
    public String Ean { get; set; } = String.Empty;
    public String Expiration { get; set; } = String.Empty;
    public String Lot { get; set; } = String.Empty;
    public bool IsParsed { get; set; } = false;

    public String RawContent { get; set; } = String.Empty;

    public static DataMatrixCode ParseDataMatrix(String datamatrix)
    {


        DataMatrixCode result = new()
        {
            IsParsed = false
        };

        result.RawContent = datamatrix;

     
        return result;
    }


    public static bool Compare(String text1, String text2)
    {
        DataMatrixCode dataMatrixCode1 = ParseDataMatrix(text1);
        DataMatrixCode dataMatrixCode2 = ParseDataMatrix(text2);

        if (dataMatrixCode1.IsParsed == false || dataMatrixCode2.IsParsed == false)
        {
            return false;
        }
        else
        {
            if (dataMatrixCode1.Lot == dataMatrixCode2.Lot && dataMatrixCode1.Expiration == dataMatrixCode2.Expiration && dataMatrixCode1.Ean == dataMatrixCode2.Ean)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }


    public DataMatrixCode()
    {
    }
}