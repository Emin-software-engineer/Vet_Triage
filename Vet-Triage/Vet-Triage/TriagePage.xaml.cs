using Vet_Triage.Models;
using Vet_Triage.Services;

namespace Vet_Triage;

[QueryProperty(nameof(PetId), "petId")]
public partial class TriagePage : ContentPage
{
    private readonly List<Pet> _savedPets;
    private string _petId = "";

    public TriagePage()
    {
        InitializeComponent();

        _savedPets = DataStore.Pets.ToList();
        if (_savedPets.Count > 0)
        {
            SavedPetPicker.ItemsSource = _savedPets.Select(p => $"{p.Emoji} {p.Name}").ToList();
            SavedPetPicker.IsVisible = true;
            SavedPetLabel.IsVisible = true;
        }
    }

    // Hayvanlarım sayfasından "Vaka Başlat" ile gelince form otomatik dolar.
    public string PetId
    {
        get => _petId;
        set
        {
            _petId = value;
            if (Guid.TryParse(value, out var id))
            {
                var index = _savedPets.FindIndex(p => p.Id == id);
                if (index >= 0) SavedPetPicker.SelectedIndex = index;
            }
        }
    }

    private void OnSavedPetChanged(object? sender, EventArgs e)
    {
        if (SavedPetPicker.SelectedIndex < 0 || SavedPetPicker.SelectedIndex >= _savedPets.Count) return;
        var pet = _savedPets[SavedPetPicker.SelectedIndex];

        PetNameEntry.Text = pet.Name;
        AnimalPicker.SelectedIndex = AnimalPicker.Items.IndexOf(pet.Species);
        AgeEntry.Text = NumberParser.Format(pet.Age);
        WeightEntry.Text = NumberParser.Format(pet.Weight);
        SavePetSwitch.IsToggled = false;
    }

    private async void OnEvaluateClicked(object sender, EventArgs e)
    {
        if (AnimalPicker.SelectedIndex < 0)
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

        var emergency = new List<string>();
        if (BreathingCheck.IsChecked) emergency.Add("Solunum güçlüğü");
        if (SeizureCheck.IsChecked) emergency.Add("Nöbet veya bilinç kaybı");
        if (BleedingCheck.IsChecked) emergency.Add("Yoğun kanama");
        if (PoisonCheck.IsChecked) emergency.Add("Zehirlenme şüphesi");

        var other = new List<string>();
        if (VomitingCheck.IsChecked) other.Add("Kusma");
        if (WeaknessCheck.IsChecked) other.Add("Halsizlik");

        if (emergency.Count == 0 && other.Count == 0 && string.IsNullOrWhiteSpace(NotesEditor.Text))
        {
            await DisplayAlert("Belirti girilmedi",
                "Lütfen en az bir belirti seç veya açıklama yaz.", "Tamam");
            return;
        }

        string petName = string.IsNullOrWhiteSpace(PetNameEntry.Text)
            ? "İsimsiz hayvan"
            : PetNameEntry.Text.Trim();
        string species = AnimalPicker.Items[AnimalPicker.SelectedIndex];

        var result = TriageEngine.Evaluate(petName, species, age, weight, emergency, other, NotesEditor.Text ?? "");
        DataStore.AddCase(result);

        if (SavePetSwitch.IsToggled && !string.IsNullOrWhiteSpace(PetNameEntry.Text))
        {
            var existing = DataStore.FindPet(petName, species);
            if (existing == null)
            {
                DataStore.SavePet(new Pet { Name = petName, Species = species, Age = age, Weight = weight });
            }
            else
            {
                existing.Age = age ?? existing.Age;
                existing.Weight = weight ?? existing.Weight;
                DataStore.SavePet(existing);
            }
        }

        // Geri tuşu forma değil ana sayfaya dönsün.
        await Shell.Current.GoToAsync($"//MainPage/{nameof(ResultPage)}?caseId={result.Id}");
    }
}
