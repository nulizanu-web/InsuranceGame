using System.Globalization;

namespace InsuranceGame;

// проверка введённых значений 
public static class InputHelper
{
    public static bool TryInt(string s, int min, int max, out int value)
    {
        value = 0;
        if (string.IsNullOrWhiteSpace(s)) return false;
        return int.TryParse(s.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out value)
               && value >= min && value <= max;
    }

    public static bool TryDouble(string s, double min, double max, out double value)
    {
        value = 0;
        if (string.IsNullOrWhiteSpace(s)) return false;
        s = s.Trim().Replace(" ", "").Replace(',', '.');
        return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out value)
               && value >= min && value <= max;
    }

    public static string Str(double v) => v.ToString("0.##", CultureInfo.InvariantCulture);
}
