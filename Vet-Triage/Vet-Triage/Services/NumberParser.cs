using System.Globalization;

namespace Vet_Triage.Services;

public static class NumberParser
{
    // "3,5" ve "3.5" ikisini de kabul eder.
    public static bool TryParse(string? text, out double value)
    {
        value = 0;
        if (string.IsNullOrWhiteSpace(text)) return false;
        return double.TryParse(text.Trim().Replace(',', '.'),
            NumberStyles.Float, CultureInfo.InvariantCulture, out value);
    }

    public static string Format(double? value) =>
        value.HasValue ? value.Value.ToString("0.##", CultureInfo.CurrentCulture) : "";
}
