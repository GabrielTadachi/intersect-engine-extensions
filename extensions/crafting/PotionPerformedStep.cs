namespace Intersect.GameObjects;

/// <summary>What the player did, already merged like recipe steps (see <see cref="PotionRecipeStep.Continues"/>).</summary>
public partial class PotionPerformedStep
{
    public PotionFireLevel FireLevel { get; set; }

    public PotionActionType Action { get; set; }

    public Guid ItemId { get; set; }

    /// <summary>Portions added or stir turns.</summary>
    public int Amount { get; set; } = 1;

    public double ExecutionQuality { get; set; } = 100;

    /// <summary>Game time when the step started.</summary>
    public DateTime At { get; set; }

    /// <summary>Boil/exposure: game minutes until the next step (or bottling). Filled by the server before evaluating.</summary>
    public int GameMinutes { get; set; }

    /// <summary>Exposure: game time the owner left the cauldron's map (or logged out); the exposure ends there.</summary>
    public DateTime? LeftAt { get; set; }

    /// <summary>Boil: cauldron temperature once per game minute of the wait. Filled by the server before evaluating.</summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public List<double> MinuteTemperatures { get; set; } = [];

    /// <summary>
    /// Like <see cref="FillWaits"/>, plus the temperature samples of every boil from the brew's fire history.
    /// </summary>
    public static void FillWaits(
        IReadOnlyList<PotionPerformedStep> steps,
        DateTime now,
        IReadOnlyList<PotionFireChange> fireChanges,
        double heatMinutes
    )
    {
        FillWaits(steps, now);
        for (var index = 0; index < steps.Count; index++)
        {
            if (steps[index].Action == PotionActionType.Boil)
            {
                var end = index + 1 < steps.Count ? steps[index + 1].At : now;
                steps[index].MinuteTemperatures = PotionHeat.SampleMinutes(fireChanges, steps[index].At, end, heatMinutes);
            }
        }
    }

    /// <summary>
    /// Fills <see cref="GameMinutes"/> of every boil/exposure from the step timestamps; a clock moved back counts as 0.
    /// An exposure ends when the owner left its map.
    /// </summary>
    public static void FillWaits(IReadOnlyList<PotionPerformedStep> steps, DateTime now)
    {
        for (var index = 0; index < steps.Count; index++)
        {
            if (!PotionRecipeStep.IsTimed(steps[index].Action))
            {
                continue;
            }

            var end = index + 1 < steps.Count ? steps[index + 1].At : now;
            if (steps[index].LeftAt is { } left && left < end)
            {
                end = left;
            }

            steps[index].GameMinutes = (int)Math.Clamp((end - steps[index].At).TotalMinutes, 0, int.MaxValue);
        }
    }
}
