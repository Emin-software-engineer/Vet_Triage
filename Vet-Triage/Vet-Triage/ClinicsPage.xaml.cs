using Vet_Triage.Services;

namespace Vet_Triage;

public partial class ClinicsPage : ContentPage
{
    public ClinicsPage()
    {
        InitializeComponent();
        ClinicNameEntry.Text = DataStore.ClinicName;
        ClinicPhoneEntry.Text = DataStore.ClinicPhone;
        UpdateSavedState();
    }

    private void UpdateSavedState()
    {
        bool hasPhone = !string.IsNullOrWhiteSpace(DataStore.ClinicPhone);
        SavedClinicActions.IsVisible = hasPhone;
        if (hasPhone)
        {
            var name = string.IsNullOrWhiteSpace(DataStore.ClinicName) ? "Kayıtlı Klinik" : DataStore.ClinicName;
            CallSavedButton.Text = $"📞 {name} – Ara";
        }
    }

    private async Task OpenMapsAsync(string query)
    {
        if (!await ExternalActions.OpenMapsSearchAsync(query))
            await DisplayAlert("Harita açılamadı", "Harita veya tarayıcı uygulaması başlatılamadı.", "Tamam");
    }

    private async void OnNearbyClicked(object? sender, EventArgs e) =>
        await OpenMapsAsync("veteriner klinik");

    private async void OnEmergencyVetClicked(object? sender, EventArgs e) =>
        await OpenMapsAsync("7/24 acil veteriner");

    private async void OnSearchClicked(object? sender, EventArgs e)
    {
        var area = CityEntry.Text?.Trim();
        if (string.IsNullOrWhiteSpace(area))
        {
            await DisplayAlert("Bölge yaz", "Lütfen bir ilçe veya şehir adı yaz.", "Tamam");
            return;
        }
        await OpenMapsAsync($"veteriner klinik {area}");
    }

    private async void OnSaveClinicClicked(object? sender, EventArgs e)
    {
        var phone = ClinicPhoneEntry.Text?.Trim() ?? "";
        int digits = phone.Count(char.IsDigit);
        if (digits < 3 || digits > 15)
        {
            await DisplayAlert("Geçersiz numara", "Lütfen geçerli bir telefon numarası yaz.", "Tamam");
            return;
        }

        DataStore.ClinicName = ClinicNameEntry.Text?.Trim() ?? "";
        DataStore.ClinicPhone = phone;
        UpdateSavedState();
        await DisplayAlert("Kaydedildi", "Klinik bilgisi kaydedildi. Ana sayfadaki 🆘 butonu artık bu kliniği arar.", "Tamam");
    }

    private async void OnCallSavedClicked(object? sender, EventArgs e)
    {
        var phone = DataStore.ClinicPhone;
        if (!ExternalActions.Dial(phone))
            await DisplayAlert("Arama yapılamadı", $"Bu cihazda arama başlatılamadı. Numara: {phone}", "Tamam");
    }

    private async void OnDeleteClinicClicked(object? sender, EventArgs e)
    {
        bool ok = await DisplayAlert("Kaydı sil", "Kayıtlı klinik bilgisi silinecek.", "Sil", "Vazgeç");
        if (!ok) return;

        DataStore.ClearClinic();
        ClinicNameEntry.Text = "";
        ClinicPhoneEntry.Text = "";
        UpdateSavedState();
    }
}
