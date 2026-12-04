using Vet_Triage.Services;

namespace Vet_Triage
{
    public partial class MainPage : ContentPage
    {
        private Guid? _lastCaseId;

        public MainPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            RefreshSummary();
        }

        private void RefreshSummary()
        {
            var cases = DataStore.Cases;
            var last = cases.FirstOrDefault();
            _lastCaseId = last?.Id;

            if (last == null)
            {
                LastCaseTitle.Text = "Henüz vaka kaydı yok";
                LastCaseSubtitle.Text = "İlk vakanı oluşturmak için dokun.";
            }
            else
            {
                LastCaseTitle.Text = $"{last.LevelEmoji} {last.PetName} • {last.LevelText}";
                LastCaseSubtitle.Text = $"{last.DateText}\n{last.Title}";
            }

            StatsLabel.Text = $"{DataStore.Pets.Count} hayvan  •  {cases.Count} vaka kaydı";
        }

        private async void OnNewCaseClicked(object? sender, EventArgs e) =>
            await Shell.Current.GoToAsync(nameof(TriagePage));

        private async void OnClinicsClicked(object? sender, EventArgs e) =>
            await Shell.Current.GoToAsync(nameof(ClinicsPage));

        private async void OnPetsClicked(object? sender, EventArgs e) =>
            await Shell.Current.GoToAsync(nameof(PetsPage));

        private async void OnHistoryClicked(object? sender, EventArgs e) =>
            await Shell.Current.GoToAsync(nameof(HistoryPage));

        private async void OnLastCaseTapped(object? sender, EventArgs e)
        {
            if (_lastCaseId.HasValue)
                await Shell.Current.GoToAsync($"{nameof(ResultPage)}?caseId={_lastCaseId.Value}");
            else
                await Shell.Current.GoToAsync(nameof(TriagePage));
        }

        // 🆘 butonu: kayıtlı acil kliniği doğrudan arar
        private async void OnEmergencyCallClicked(object? sender, EventArgs e)
        {
            var phone = DataStore.ClinicPhone;
            if (string.IsNullOrWhiteSpace(phone))
            {
                bool go = await DisplayAlert(
                    "Kayıtlı klinik yok",
                    "Acil durumda tek dokunuşla aramak için bir klinik numarası kaydedebilirsin.",
                    "Klinik sayfasına git", "Vazgeç");
                if (go) await Shell.Current.GoToAsync(nameof(ClinicsPage));
                return;
            }

            var name = string.IsNullOrWhiteSpace(DataStore.ClinicName) ? "Kayıtlı klinik" : DataStore.ClinicName;
            bool call = await DisplayAlert("Acil arama", $"{name} aranacak:\n{phone}", "Ara", "Vazgeç");
            if (call && !ExternalActions.Dial(phone))
                await DisplayAlert("Arama yapılamadı",
                    $"Bu cihazda arama başlatılamadı. Numara: {phone}", "Tamam");
        }
    }
}
