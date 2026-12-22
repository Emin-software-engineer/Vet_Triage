using Vet_Triage.Models;
using Vet_Triage.Services;

namespace Vet_Triage;

public partial class PetsPage : ContentPage
{
    private Pet? _editing;

    public PetsPage()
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
        var pets = DataStore.Pets.ToList();
        BindableLayout.SetItemsSource(PetsLayout, pets);
        EmptyLabel.IsVisible = pets.Count == 0;
    }

    private void ResetForm()
    {
        _editing = null;
        NameEntry.Text = "";
        SpeciesPicker.SelectedIndex = -1;
        AgeEntry.Text = "";
        WeightEntry.Text = "";
        FormTitle.Text = "YENİ HAYVAN EKLE";
        SaveButton.Text = "Kaydet";
        CancelButton.IsVisible = false;
    }

    private async void OnSaveClicked(object? sender, EventArgs e)
    {
        var name = NameEntry.Text?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(name))
        {
            await DisplayAlert("Eksik bilgi", "Lütfen hayvanın adını yaz.", "Tamam");
            return;
        }
        if (SpeciesPicker.SelectedIndex < 0)
        {
            await DisplayAlert("Eksik bilgi", "Lütfen hayvan türünü seç.", "Tamam");
            return;
        }

        double? age = null, weight = null;
        if (!string.IsNullOrWhiteSpace(AgeEntry.Text))
        {
            if (!NumberParser.TryParse(AgeEntry.Text, out var a) || a < 0 || a > 40)
            {
                await DisplayAlert("Geçersiz yaş", "Yaşı 0 ile 40 arasında bir sayı olarak gir.", "Tamam");
                return;
            }
            age = a;
        }
        if (!string.IsNullOrWhiteSpace(WeightEntry.Text))
        {
            if (!NumberParser.TryParse(WeightEntry.Text, out var w) || w <= 0 || w > 150)
            {
                await DisplayAlert("Geçersiz kilo", "Kiloyu 0 ile 150 kg arasında bir sayı olarak gir.", "Tamam");
                return;
            }
            weight = w;
        }

        var species = SpeciesPicker.Items[SpeciesPicker.SelectedIndex];

        var duplicate = DataStore.FindPet(name, species);
        if (duplicate != null && duplicate.Id != _editing?.Id)
        {
            await DisplayAlert("Zaten kayıtlı", $"{name} ({species}) zaten listende var.", "Tamam");
            return;
        }

        var pet = _editing ?? new Pet();
        pet.Name = name;
        pet.Species = species;
        pet.Age = age;
        pet.Weight = weight;
        DataStore.SavePet(pet);

        ResetForm();
        RefreshList();
    }

    private void OnCancelEditClicked(object? sender, EventArgs e) => ResetForm();

    private static Pet? PetFrom(object? sender) => (sender as BindableObject)?.BindingContext as Pet;

    private async void OnEditClicked(object? sender, EventArgs e)
    {
        var pet = PetFrom(sender);
        if (pet == null) return;

        _editing = pet;
        NameEntry.Text = pet.Name;
        SpeciesPicker.SelectedIndex = SpeciesPicker.Items.IndexOf(pet.Species);
        AgeEntry.Text = NumberParser.Format(pet.Age);
        WeightEntry.Text = NumberParser.Format(pet.Weight);
        FormTitle.Text = $"{pet.Name.ToUpper(new System.Globalization.CultureInfo("tr-TR"))} BİLGİLERİNİ DÜZENLE";
        SaveButton.Text = "Güncelle";
        CancelButton.IsVisible = true;

        await RootScroll.ScrollToAsync(0, 0, true);
    }

    private async void OnDeleteClicked(object? sender, EventArgs e)
    {
        var pet = PetFrom(sender);
        if (pet == null) return;

        bool ok = await DisplayAlert("Hayvanı sil",
            $"{pet.Name} listeden silinecek. Geçmiş vaka kayıtları korunur.", "Sil", "Vazgeç");
        if (!ok) return;

        if (_editing?.Id == pet.Id) ResetForm();
        DataStore.DeletePet(pet.Id);
        RefreshList();
    }

    private async void OnStartCaseClicked(object? sender, EventArgs e)
    {
        var pet = PetFrom(sender);
        if (pet == null) return;
        await Shell.Current.GoToAsync($"{nameof(TriagePage)}?petId={pet.Id}");
    }
}
