using System.Globalization;
using Vet_Triage.Models;

namespace Vet_Triage.Services;

/// <summary>
/// Basit kural tabanlı yönlendirme. Teşhis koymaz; yalnızca aciliyet seviyesi önerir
/// ve şüphede her zaman daha temkinli seviyeyi seçer.
/// </summary>
public static class TriageEngine
{
    private static readonly CultureInfo Tr = new("tr-TR");

    private static readonly string[] EmergencyKeywords =
    {
        "nefes alam", "nefes darl", "nefessiz", "bayıl", "bilinci", "nöbet", "kasıl",
        "morar", "mavi dil", "araba çarp", "çarptı", "kan kus", "kanlı kus"
    };

    private static readonly string[] UrgentKeywords =
    {
        "çikolata", "zehir", "yuttu", "yutmuş", "ilaç", "kanama", "kanlı", "şişkin", "karnı şiş",
        "yemiyor", "su içmiyor", "idrar yap", "sürekli kus"
    };

    public static TriageCase Evaluate(
        string petName,
        string species,
        double? age,
        double? weight,
        IReadOnlyList<string> emergencySymptoms,
        IReadOnlyList<string> otherSymptoms,
        string notes)
    {
        var reasons = new List<string>();
        var level = TriageLevel.Monitor;

        void Raise(TriageLevel to) { if (to > level) level = to; }

        foreach (var s in emergencySymptoms)
        {
            reasons.Add($"Acil belirti seçildi: {s}");
            Raise(TriageLevel.Emergency);
        }

        var lowered = (notes ?? "").ToLower(Tr);
        var emergencyHit = EmergencyKeywords.FirstOrDefault(k => lowered.Contains(k));
        if (emergencyHit != null)
        {
            reasons.Add($"Açıklamada ciddi olabilecek bir ifade geçiyor (\"{emergencyHit}…\").");
            Raise(TriageLevel.Emergency);
        }
        else
        {
            var urgentHit = UrgentKeywords.FirstOrDefault(k => lowered.Contains(k));
            if (urgentHit != null)
            {
                reasons.Add($"Açıklamada dikkat gerektiren bir ifade geçiyor (\"{urgentHit}…\").");
                Raise(TriageLevel.Urgent);
            }
        }

        if (otherSymptoms.Count >= 2)
        {
            reasons.Add("Birden fazla belirti bir arada görülüyor: " + string.Join(", ", otherSymptoms) + ".");
            Raise(TriageLevel.Urgent);
        }
        else if (otherSymptoms.Count == 1)
        {
            reasons.Add($"Belirti seçildi: {otherSymptoms[0]}.");
        }

        bool hasAnySymptom = emergencySymptoms.Count > 0 || otherSymptoms.Count > 0 ||
                             !string.IsNullOrWhiteSpace(notes);

        if (hasAnySymptom && level < TriageLevel.Emergency)
        {
            if (age.HasValue && age.Value <= 0.5)
            {
                reasons.Add("Yavru hayvanlar (6 aydan küçük) çok hızlı kötüleşebilir.");
                Raise(TriageLevel.Urgent);
            }
            else if (age.HasValue && age.Value >= 10)
            {
                reasons.Add("Yaşlı hayvanlarda (10+ yaş) belirtiler daha riskli seyredebilir.");
                Raise(TriageLevel.Urgent);
            }

            if (species == "Diğer")
            {
                reasons.Add("Kuş, tavşan, kemirgen gibi türler hastalığı geç belli eder; belirti varsa temkinli olunmalı.");
                Raise(TriageLevel.Urgent);
            }
        }

        if (reasons.Count == 0)
            reasons.Add("Seçilen belirtilere göre acil bir işaret bulunmadı.");

        var result = new TriageCase
        {
            PetName = petName,
            Species = species,
            Age = age,
            Weight = weight,
            Symptoms = emergencySymptoms.Concat(otherSymptoms).ToList(),
            Notes = (notes ?? "").Trim(),
            Level = level,
            Reasons = reasons
        };

        switch (level)
        {
            case TriageLevel.Emergency:
                result.Title = "Acil veteriner desteği gerekli";
                result.Advice =
                    "Beklemeden en yakın acil veteriner kliniğini ara veya hayvanı oraya götür. " +
                    "Yolda sakin ve güvende tut, kendi başına ilaç verme; klinikten telefonla yönlendirme iste.";
                break;
            case TriageLevel.Urgent:
                result.Title = "Bugün veteriner görüşmesi önerilir";
                result.Advice =
                    "Bugün bir veteriner kliniğiyle iletişime geçip durumu anlat. " +
                    "Nefes sıkıntısı, nöbet, yoğun kanama veya bilinç değişikliği olursa acil kliniğe git.";
                break;
            default:
                result.Title = "Yakından takip et";
                result.Advice =
                    "Belirtileri 24 saat boyunca yakından izle; iştah, su tüketimi ve davranış değişirse " +
                    "veya belirtiler artarsa veterinere başvur. Emin değilsen yine de bir veterinere danış.";
                break;
        }

        return result;
    }
}
