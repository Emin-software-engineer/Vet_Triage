namespace Vet_Triage.Services;

public static class ExternalActions
{
    /// <summary>Telefon uygulamasını numara girilmiş şekilde açar. Desteklenmiyorsa false döner.</summary>
    public static bool Dial(string phone)
    {
        try
        {
            var clean = new string(phone.Where(c => char.IsDigit(c) || c == '+').ToArray());
            if (clean.Length < 3 || !PhoneDialer.Default.IsSupported) return false;
            PhoneDialer.Default.Open(clean);
            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>Harita uygulamasında (veya tarayıcıda) arama açar.</summary>
    public static async Task<bool> OpenMapsSearchAsync(string query)
    {
        try
        {
            var uri = new Uri("https://www.google.com/maps/search/?api=1&query=" + Uri.EscapeDataString(query));
            return await Launcher.Default.OpenAsync(uri);
        }
        catch
        {
            return false;
        }
    }
}
