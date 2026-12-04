namespace Intersect.GameObjects;

/// <summary>
/// Mastery of a recipe, derived from valid brews (good quality or better, outside routine mode). Thresholds are in
/// <c>Potions.PracticedBrews</c> / <c>MasteredBrews</c> / <c>ExpertBrews</c>.
/// </summary>
public enum PotionMastery
{
    Unknown = 0,

    /// <summary>Knows the recipe.</summary>
    Learned = 1,

    /// <summary>Unlocks batches of x2.</summary>
    Practiced = 2,

    /// <summary>Unlocks batches of x3 and routine mode.</summary>
    Mastered = 3,

    Expert = 4,
}

public static class PotionMasteryExtensions
{
    public static string ToLabel(this PotionMastery mastery) => mastery switch
    {
        PotionMastery.Learned => "Aprendida",
        PotionMastery.Practiced => "Praticada",
        PotionMastery.Mastered => "Dominada",
        PotionMastery.Expert => "Especialista",
        _ => "Desconhecida",
    };

    /// <summary>Largest batch a mastery allows: Practiced x2, Mastered x3.</summary>
    public static int MaxBatch(this PotionMastery mastery) =>
        mastery >= PotionMastery.Mastered ? 3 : mastery >= PotionMastery.Practiced ? 2 : 1;
}
