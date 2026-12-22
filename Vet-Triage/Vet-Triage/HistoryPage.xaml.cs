using Vet_Triage.Models;
using Vet_Triage.Services;

namespace Vet_Triage;

public partial class HistoryPage : ContentPage
{
    public HistoryPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        RefreshList();
    }

    private void RefreshList()
    {
        var cases = DataStore.Cases.ToList();
        BindableLayout.SetItemsSource(CasesLayout, cases);
        EmptyState.IsVisible = cases.Count == 0;
        ClearButton.IsVisible = cases.Count > 0;
    }

    private static TriageCase? CaseFrom(object? sender) =>
        (sender as BindableObject)?.BindingContext as TriageCase;

    private async void OpenCase(TriageCase? c)
    {
        if (c == null) return;
        await Shell.Current.GoToAsync($"{nameof(ResultPage)}?caseId={c.Id}");
    }

    private void OnCaseTapped(object? sender, EventArgs e) => OpenCase(CaseFrom(sender));

    private void OnOpenClicked(object? sender, EventArgs e) => OpenCase(CaseFrom(sender));

    private async void OnDeleteClicked(object? sender, EventArgs e)
    {
        var c = CaseFrom(sender);
        if (c == null) return;

        bool ok = await DisplayAlert("Vakayı sil",
            $"{c.PetName} için {c.DateText} tarihli vaka silinecek.", "Sil", "Vazgeç");
        if (!ok) return;

        DataStore.DeleteCase(c.Id);
        RefreshList();
    }

    private async void OnClearAllClicked(object? sender, EventArgs e)
    {
        bool ok = await DisplayAlert("Tüm geçmişi temizle",
            "Bütün vaka kayıtları kalıcı olarak silinecek. Emin misin?", "Hepsini Sil", "Vazgeç");
        if (!ok) return;

        DataStore.ClearCases();
        RefreshList();
    }

    private async void OnNewCaseClicked(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync(nameof(TriagePage));
}
