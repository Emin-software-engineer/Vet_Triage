using System.Text.Json;
using Vet_Triage.Models;

namespace Vet_Triage.Services;

/// <summary>Hayvanlar ve vakalar cihazda JSON dosyası olarak saklanır.</summary>
public static class DataStore
{
    private static List<Pet>? _pets;
    private static List<TriageCase>? _cases;

    private static string PetsPath => Path.Combine(FileSystem.AppDataDirectory, "pets.json");
    private static string CasesPath => Path.Combine(FileSystem.AppDataDirectory, "cases.json");

    private static List<T> Load<T>(string path)
    {
        try
        {
            if (File.Exists(path))
                return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(path)) ?? new List<T>();
        }
        catch
        {
            // Bozuk dosya: boş listeyle devam et.
        }
        return new List<T>();
    }

    private static void Save<T>(string path, List<T> items)
    {
        try { File.WriteAllText(path, JsonSerializer.Serialize(items)); }
        catch { /* disk hatası uygulamayı çökertmesin */ }
    }

    // ---------- Hayvanlar ----------
    private static List<Pet> PetList => _pets ??= Load<Pet>(PetsPath);
    public static IReadOnlyList<Pet> Pets => PetList;

    public static Pet? FindPet(string name, string species) =>
        PetList.FirstOrDefault(p =>
            string.Equals(p.Name, name.Trim(), StringComparison.CurrentCultureIgnoreCase) &&
            string.Equals(p.Species, species, StringComparison.Ordinal));

    public static Pet? GetPet(Guid id) => PetList.FirstOrDefault(p => p.Id == id);

    public static void SavePet(Pet pet)
    {
        var list = PetList;
        var index = list.FindIndex(p => p.Id == pet.Id);
        if (index >= 0) list[index] = pet; else list.Add(pet);
        list.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.CurrentCultureIgnoreCase));
        Save(PetsPath, list);
    }

    public static void DeletePet(Guid id)
    {
        PetList.RemoveAll(p => p.Id == id);
        Save(PetsPath, PetList);
    }

    // ---------- Vakalar ----------
    private static List<TriageCase> CaseList => _cases ??= Load<TriageCase>(CasesPath);
    public static IReadOnlyList<TriageCase> Cases => CaseList;

    public static TriageCase? GetCase(Guid id) => CaseList.FirstOrDefault(c => c.Id == id);

    public static void AddCase(TriageCase triageCase)
    {
        CaseList.Insert(0, triageCase); // en yeni en üstte
        Save(CasesPath, CaseList);
    }

    public static void DeleteCase(Guid id)
    {
        CaseList.RemoveAll(c => c.Id == id);
        Save(CasesPath, CaseList);
    }

    public static void ClearCases()
    {
        CaseList.Clear();
        Save(CasesPath, CaseList);
    }

    // ---------- Kayıtlı klinik ----------
    public static string ClinicName
    {
        get => Preferences.Default.Get("clinic_name", "");
        set => Preferences.Default.Set("clinic_name", value ?? "");
    }

    public static string ClinicPhone
    {
        get => Preferences.Default.Get("clinic_phone", "");
        set => Preferences.Default.Set("clinic_phone", value ?? "");
    }

    public static void ClearClinic()
    {
        Preferences.Default.Remove("clinic_name");
        Preferences.Default.Remove("clinic_phone");
    }
}
