using System.Text.Json.Serialization;

namespace Vet_Triage.Models;

public enum TriageLevel
{
    Monitor = 0,
    Urgent = 1,
    Emergency = 2
}

public class Pet
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public string Species { get; set; } = "";
    public double? Age { get; set; }
    public double? Weight { get; set; }

    [JsonIgnore]
    public string Emoji => Species switch
    {
        "Kedi" => "🐱",
        "Köpek" => "🐶",
        _ => "🐾"
    };

    [JsonIgnore]
    public string Details
    {
        get
        {
            var parts = new List<string> { Species };
            if (Age.HasValue) parts.Add($"{Services.NumberParser.Format(Age)} yaş");
            if (Weight.HasValue) parts.Add($"{Services.NumberParser.Format(Weight)} kg");
            return string.Join(" • ", parts);
        }
    }
}

public class TriageCase
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public string PetName { get; set; } = "İsimsiz hayvan";
    public string Species { get; set; } = "";
    public double? Age { get; set; }
    public double? Weight { get; set; }
    public List<string> Symptoms { get; set; } = new();
    public string Notes { get; set; } = "";
    public TriageLevel Level { get; set; }
    public string Title { get; set; } = "";
    public string Advice { get; set; } = "";
    public List<string> Reasons { get; set; } = new();

    [JsonIgnore]
    public Color LevelColor => Level switch
    {
        TriageLevel.Emergency => Color.FromArgb("#B3261E"),
        TriageLevel.Urgent => Color.FromArgb("#8A4C16"),
        _ => Color.FromArgb("#176B52")
    };

    [JsonIgnore]
    public Color LevelBackground => Level switch
    {
        TriageLevel.Emergency => Color.FromArgb("#FDE9E5"),
        TriageLevel.Urgent => Color.FromArgb("#FFF3E4"),
        _ => Color.FromArgb("#DDF3E8")
    };

    [JsonIgnore]
    public string LevelEmoji => Level switch
    {
        TriageLevel.Emergency => "🚨",
        TriageLevel.Urgent => "⚠️",
        _ => "🩺"
    };

    [JsonIgnore]
    public string LevelText => Level switch
    {
        TriageLevel.Emergency => "ACİL",
        TriageLevel.Urgent => "Bugün veteriner",
        _ => "Takip"
    };

    [JsonIgnore]
    public string DateText => CreatedAt.ToString("dd MMM yyyy • HH:mm", new System.Globalization.CultureInfo("tr-TR"));

    [JsonIgnore]
    public string SymptomSummary =>
        Symptoms.Count > 0 ? string.Join(", ", Symptoms) : "Yalnızca açıklama girildi";

    [JsonIgnore]
    public string PetInfo
    {
        get
        {
            var parts = new List<string>();
            if (!string.IsNullOrWhiteSpace(Species)) parts.Add(Species);
            if (Age.HasValue) parts.Add($"{Services.NumberParser.Format(Age)} yaş");
            if (Weight.HasValue) parts.Add($"{Services.NumberParser.Format(Weight)} kg");
            return parts.Count == 0 ? PetName : $"{PetName} • {string.Join(" • ", parts)}";
        }
    }

    public string ToShareText()
    {
        var lines = new List<string>
        {
            "Vet-Triage vaka özeti",
            $"Hayvan: {PetInfo}",
            $"Tarih: {DateText}",
            $"Sonuç: {Title}",
            $"Belirtiler: {SymptomSummary}"
        };
        if (!string.IsNullOrWhiteSpace(Notes)) lines.Add($"Not: {Notes}");
        lines.Add("");
        lines.Add("Bu özet teşhis değildir; veteriner hekim değerlendirmesinin yerine geçmez.");
        return string.Join(Environment.NewLine, lines);
    }
}
