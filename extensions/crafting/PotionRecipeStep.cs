using Intersect.Framework.Core.GameObjects.Calendar;

namespace Intersect.GameObjects;

/// <summary>
/// One step of a potion recipe. Format v2 is a superset of v1: the v2 fields default to the exact v1 behaviour
/// (one unit, no timing, no tolerance, fatal), so recipes saved before v2 load unchanged.
/// </summary>
public partial class PotionRecipeStep
{
    public PotionFireLevel FireLevel { get; set; }

    public PotionActionType Action { get; set; }

    public Guid ItemId { get; set; }

    /// <summary>Portions added (<see cref="PotionActionType.AddIngredient"/>) or turns (stir).</summary>
    public int Amount { get; set; } = 1;

    /// <summary><see cref="PotionActionType.Boil"/>: game minutes to wait before the next action; 0 = no timing.</summary>
    public int GameMinutes { get; set; }

    /// <summary>Allowed difference in <see cref="Amount"/> (or <see cref="GameMinutes"/> for boil) at full quality.</summary>
    public int Tolerance { get; set; }

    /// <summary>Missing the tolerance fails the brew; otherwise it only lowers quality.</summary>
    public bool Fatal { get; set; } = true;

    public int QualityWeight { get; set; } = 1;

    /// <summary>
    /// <see cref="PotionActionType.Boil"/> with a temperature range (°C, both 0 = none): the fire level is not
    /// compared; the share of the wait spent inside the range scales the step quality.
    /// </summary>
    public int MinTemperature { get; set; }

    public int MaxTemperature { get; set; }

    public bool HasTemperatureRange => MaxTemperature > 0 && MaxTemperature >= MinTemperature;

    /// <summary>Sky window: moon phases allowed (None = any). Checked at the step's time, or every minute of an exposure.</summary>
    public MoonPhaseMask MoonPhases { get; set; }

    /// <summary>Game hours [<see cref="FromHour"/>, <see cref="ToHour"/>); equal = any hour; From &gt; To wraps midnight.</summary>
    public int FromHour { get; set; }

    public int ToHour { get; set; }

    /// <summary>
    /// <see cref="PotionActionType.Expose"/>: any minute outside the sky window fails the step. Off: only the longest
    /// unbroken stretch inside the window counts (an interrupted exposure starts over).
    /// </summary>
    public bool InterruptFails { get; set; }

    public bool HasSkyWindow => MoonPhases != MoonPhaseMask.None || FromHour != ToHour;

    /// <summary>True when the moon phase and the hour at game time <paramref name="at"/> are inside the sky window.</summary>
    public bool SkyAllows(DateTime at, DateTime anchorDate, MoonPhase anchorPhase, int cycleLengthDays = GameCalendar.CycleLengthDays)
    {
        if (MoonPhases != MoonPhaseMask.None)
        {
            var phase = GameCalendar.GetMoonPhase(at, anchorDate, anchorPhase, cycleLengthDays);
            if ((MoonPhases & GameCalendar.ToMask(phase)) == 0)
            {
                return false;
            }
        }

        var hour = at.Hour;
        return FromHour == ToHour ||
               (FromHour < ToHour ? hour >= FromHour && hour < ToHour : hour >= FromHour || hour < ToHour);
    }

    /// <summary>Waits measured in game minutes: boil and exposure.</summary>
    public static bool IsTimed(PotionActionType action) => action is PotionActionType.Boil or PotionActionType.Expose;


    /// <summary>
    /// True when an action continues the previous step instead of starting a new one: same add (same item) or same
    /// stir at the same fire. Timed steps (boil, exposure) never merge, each is its own wait.
    /// </summary>
    public static bool Continues(
        PotionActionType action,
        PotionFireLevel fireLevel,
        Guid itemId,
        PotionActionType nextAction,
        PotionFireLevel nextFireLevel,
        Guid nextItemId
    ) =>
        !IsTimed(action) &&
        action == nextAction &&
        fireLevel == nextFireLevel &&
        (action != PotionActionType.AddIngredient || itemId == nextItemId);
}
