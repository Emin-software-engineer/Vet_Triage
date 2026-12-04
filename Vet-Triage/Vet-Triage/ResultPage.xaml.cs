using Vet_Triage.Models;
using Vet_Triage.Services;

namespace Vet_Triage;

[QueryProperty(nameof(CaseId), "caseId")]
public partial class ResultPage : ContentPage
{
    private TriageCase? _case;
    private string _caseId = "";

    public ResultPage()
    {
        InitializeComponent();
    }

    public string CaseId
    {
        get => _caseId;
        set
        {
            _caseId = value;
            Load();
        }
    }

    private void Load()
    {
        _case = Guid.TryParse(_caseId, out var id) ? DataStore.GetCase(id) : null;

        ResultContent.IsVisible = _case != null;
        MissingLabel.IsVisible = _case == null;
        if (_case == null) return;

        BannerBorder.BackgroundColor = _case.LevelBackground;
        BannerEmoji.Text = _case.LevelEmoji;
        BannerTitle.Text = _case.Title;
        BannerTitle.TextColor = _case.LevelColor;
        BannerAdvice.Text = _case.Advice;

        PetInfoLabel.Text = _case.PetInfo;
        DateLabel.Text = _case.DateText;
        SymptomsLabel.Text = _case.SymptomSummary;

        bool hasNotes = !string.IsNullOrWhiteSpace(_case.Notes);
        NotesTitle.IsVisible = hasNotes;
        NotesLabel.IsVisible = hasNotes;
        NotesLabel.Text = _case.Notes;

        while (ReasonsLayout.Children.Count > 1)
            ReasonsLayout.Children.RemoveAt(ReasonsLayout.Children.Count - 1);
        foreach (var reason in _case.Reasons)
        {
            ReasonsLayout.Children.Add(new Label
            {
                Text = "• " + reason,
                TextColor = Color.FromArgb("#3A4A43"),
                LineBreakMode = LineBreakMode.WordWrap
            });
        }

        CallButton.BackgroundColor = _case.Level == TriageLevel.Monitor
            ? Color.FromArgb("#4B7F6C")
            : Color.FromArgb("#B3261E");
    }

    private async void OnCallClinicClicked(object? sender, EventArgs e)
    {
        var phone = DataStore.ClinicPhone;
        if (string.IsNullOrWhiteSpace(phone))
        {
            bool go = await DisplayAlert(
                "Kayıtlı klinik yok",
                "Henüz bir klinik numarası kaydetmemişsin. Klinik rehberinde kaydedebilirsin.",
                "Klinik rehberi", "Vazgeç");
            if (go) await Shell.Current.GoToAsync(nameof(ClinicsPage));
            return;
        }

        if (!ExternalActions.Dial(phone))
            await DisplayAlert("Arama yapılamadı", $"Bu cihazda arama başlatılamadı. Numara: {phone}", "Tamam");
    }

    private async void OnNearbyClicked(object? sender, EventArgs e)
    {
        var query = _case?.Level == TriageLevel.Emergency ? "7/24 acil veteriner" : "veteriner klinik";
        if (!await ExternalActions.OpenMapsSearchAsync(query))
            await DisplayAlert("Harita açılamadı", "Harita veya tarayıcı uygulaması başlatılamadı.", "Tamam");
    }

    private async void OnClinicsClicked(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync(nameof(ClinicsPage));

    private async void OnShareClicked(object? sender, EventArgs e)
    {
        if (_case == null) return;
        try
        {
            await Share.Default.RequestAsync(new ShareTextRequest
            {
                Title = "Vet-Triage vaka özeti",
                Text = _case.ToShareText()
            });
        }
        catch
        {
            await DisplayAlert("Paylaşılamadı", "Bu cihazda paylaşım başlatılamadı.", "Tamam");
        }
    }

    private async void OnHistoryClicked(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync($"//MainPage/{nameof(HistoryPage)}");

    private async void OnHomeClicked(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync("//MainPage");
}
