using UnityEngine;

public class ColorController : MonoBehaviour
{
    public const string redHex = "#E60000";
    public const string blueHex = "#0000FE";
    public const string greenHex = "#7BFF30";
    public const string yellowHex = "#FFFF00";
    public const string purpleHex = "#FF00FE";

    public static Color hexToColor(string hexC)
    {
        Color c = Color.white;
        if (ColorUtility.TryParseHtmlString(hexC, out Color nc))
            c = nc;
            
        return c;
    }

    public static Color red { get { return hexToColor(redHex); } }
    public static Color blue { get { return hexToColor(blueHex); } }
    public static Color green { get { return hexToColor(greenHex); } }
    public static Color yellow { get { return hexToColor(yellowHex); } }
    public static Color purple { get { return hexToColor(purpleHex); } }
}
