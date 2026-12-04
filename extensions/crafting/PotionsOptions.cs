using System.Runtime.Serialization;
using Intersect.GameObjects;

namespace Intersect.Config;

public partial class PotionsOptions
{
    public List<PotionFireLevelConfig> FireLevels { get; set; } = CreateDefaultFireLevels();

    public List<PotionActionConfig> Actions { get; set; } = CreateDefaultActions();

    /// <summary>
    /// Legacy behaviour: roll the cauldron success chance even after the right sequence. Off by default: a correct
    /// sequence always succeeds (quality, not luck, decides the result).
    /// </summary>
    public bool LegacySuccessRoll { get; set; }

    /// <summary>Brew quality needed for the common result; below it the brew fails.</summary>
    public int CommonQualityMin { get; set; } = 50;

    /// <summary>Brew quality needed for the recipe's good result (when it has one).</summary>
    public int GoodQualityMin { get; set; } = 70;

    /// <summary>Brew quality needed for the exceptional result; only an annotated version of a recipe reaches it.</summary>
    public int ExceptionalQualityMin { get; set; } = 95;

    /// <summary>
    /// Real minutes a paused (window closed, logout, death) or idle brew is kept. Its station stays locked meanwhile;
    /// after it the brew is lost with everything already added.
    /// </summary>
    public int BrewKeepMinutes { get; set; } = 10;

    /// <summary>Quality lost each time an active step is resumed after a pause (pauses during a boil cost nothing).</summary>
    public int ResumeQualityPenalty { get; set; } = 10;

    /// <summary>
    /// Fatal boil step with a temperature range: percentage of its game minutes that must stay inside the range.
    /// Below it the brew fails; above it the share still scales the step quality.
    /// </summary>
    public int MinTemperatureShare { get; set; } = 50;

    public Guid IgniteSpellId { get; set; }

    /// <summary>Optional engine-specific cleaning action identifier.</summary>
    public Guid CleanSpellId { get; set; }

    /// <summary>Quality lost per dirt level above a recipe's limit (recipes with the Penalty dirt mode).</summary>
    public int DirtQualityPenalty { get; set; } = 10;

    /// <summary>Valid brews (quality >= <see cref="GoodQualityMin"/>, outside routine mode) for the Practiced mastery.</summary>
    public int PracticedBrews { get; set; } = 10;

    public int MasteredBrews { get; set; } = 30;

    public int ExpertBrews { get; set; } = 100;

    /// <summary>Share of the skill XP a routine-mode brew gives.</summary>
    public int RoutineExperiencePercent { get; set; } = 50;

    /// <summary>Mastery of a known recipe from its valid brew count.</summary>
    public PotionMastery GetMastery(int masteryBrews) =>
        masteryBrews >= ExpertBrews ? PotionMastery.Expert
        : masteryBrews >= MasteredBrews ? PotionMastery.Mastered
        : masteryBrews >= PracticedBrews ? PotionMastery.Practiced
        : PotionMastery.Learned;

    /// <summary>Valid brews needed for the next mastery; 0 once Expert.</summary>
    public int GetNextMasteryBrews(int masteryBrews) =>
        masteryBrews < PracticedBrews ? PracticedBrews
        : masteryBrews < MasteredBrews ? MasteredBrews
        : masteryBrews < ExpertBrews ? ExpertBrews
        : 0;

    /// <summary>Temperature (°C) a fire level drives the cauldron to; 0 in the config uses the built-in default.</summary>
    public int GetFireTemperature(PotionFireLevel level)
    {
        var configured = FireLevels.FirstOrDefault(
            entry => string.Equals(entry.Id, level.ToString(), StringComparison.OrdinalIgnoreCase)
        )?.Temperature ?? 0;

        return configured > 0 ? configured : DefaultFireTemperature(level);
    }

    public static int DefaultFireTemperature(PotionFireLevel level) => level switch
    {
        PotionFireLevel.Off => 20,
        PotionFireLevel.Low => 60,
        PotionFireLevel.Medium => 85,
        _ => 100,
    };

    [OnDeserializing]
    internal void OnDeserializingMethod(StreamingContext context)
    {
        FireLevels.Clear();
        Actions.Clear();
    }

    [OnDeserialized]
    internal void OnDeserializedMethod(StreamingContext context) => Validate();

    public void Validate()
    {
        if (FireLevels.Count == 0)
        {
            FireLevels = CreateDefaultFireLevels();
        }

        if (Actions.Count == 0)
        {
            Actions = CreateDefaultActions();
        }

        foreach (PotionFireLevel level in Enum.GetValues<PotionFireLevel>())
        {
            if (!FireLevels.Any(entry =>
                    string.Equals(entry.Id, level.ToString(), StringComparison.OrdinalIgnoreCase)))
            {
                FireLevels.Add(
                    new PotionFireLevelConfig
                    {
                        Id = level.ToString(),
                        Label = level.ToString(),
                    }
                );
            }
        }

        foreach (PotionActionType action in Enum.GetValues<PotionActionType>())
        {
            if (!Actions.Any(entry =>
                    string.Equals(entry.Id, action.ToString(), StringComparison.OrdinalIgnoreCase)))
            {
                Actions.Add(CreateDefaultAction(action));
            }
        }

        FireLevels = [..FireLevels.Where(entry => TryParseFireLevel(entry.Id, out _))];
        Actions = [..Actions.Where(entry => TryParseAction(entry.Id, out _))];
    }

    public static List<PotionFireLevelConfig> CreateDefaultFireLevels() =>
    [
        new() { Id = nameof(PotionFireLevel.Off), Label = "Fire Out" },
        new() { Id = nameof(PotionFireLevel.Low), Label = "Low Fire" },
        new() { Id = nameof(PotionFireLevel.Medium), Label = "Medium Fire" },
        new() { Id = nameof(PotionFireLevel.High), Label = "High Fire" },
    ];

    public static List<PotionActionConfig> CreateDefaultActions() =>
    [
        CreateDefaultAction(PotionActionType.AddIngredient),
        CreateDefaultAction(PotionActionType.Boil),
        CreateDefaultAction(PotionActionType.StirClockwise),
        CreateDefaultAction(PotionActionType.StirCounterClockwise),
        CreateDefaultAction(PotionActionType.Crush),
        CreateDefaultAction(PotionActionType.Cut),
        CreateDefaultAction(PotionActionType.Weigh),
        CreateDefaultAction(PotionActionType.Expose),
    ];

    public static PotionActionConfig CreateDefaultAction(PotionActionType action) =>
        new()
        {
            Id = action.ToString(),
            Label = action switch
            {
                PotionActionType.AddIngredient => "Add Ingredient",
                PotionActionType.Boil => "Boil",
                PotionActionType.StirClockwise => "Stir Clockwise",
                PotionActionType.StirCounterClockwise => "Stir Counter-Clockwise",
                PotionActionType.Crush => "Triturar",
                PotionActionType.Cut => "Cortar",
                PotionActionType.Weigh => "Pesar",
                PotionActionType.Expose => "Expor ao céu",
                _ => action.ToString(),
            },
            RequiresIngredient = action == PotionActionType.AddIngredient || action is PotionActionType.Crush or PotionActionType.Cut or PotionActionType.Weigh,
            Enabled = true,
        };

    public static bool TryParseFireLevel(string id, out PotionFireLevel fireLevel) =>
        Enum.TryParse(id, ignoreCase: true, out fireLevel);

    public static bool TryParseAction(string id, out PotionActionType action) =>
        Enum.TryParse(id, ignoreCase: true, out action);
}

public class PotionFireLevelConfig
{
    public string Id { get; set; } = string.Empty;

    public string Label { get; set; } = string.Empty;

    /// <summary>Cauldron temperature (°C) this fire tends to; 0 = built-in default.</summary>
    public int Temperature { get; set; }
}

public class PotionActionConfig
{
    public string Id { get; set; } = string.Empty;

    public string Label { get; set; } = string.Empty;

    public bool RequiresIngredient { get; set; }

    public bool Enabled { get; set; } = true;
}
