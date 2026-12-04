namespace Intersect.Framework.Core.GameObjects.Calendar;

public enum MoonPhase : byte
{
    NewMoon = 0,
    WaxingCrescent,
    FirstQuarter,
    WaxingGibbous,
    FullMoon,
    WaningGibbous,
    LastQuarter,
    WaningCrescent,
}

[Flags]
public enum WeekdayMask : byte
{
    None = 0,
    Sunday = 1 << 0,
    Monday = 1 << 1,
    Tuesday = 1 << 2,
    Wednesday = 1 << 3,
    Thursday = 1 << 4,
    Friday = 1 << 5,
    Saturday = 1 << 6,
    All = Sunday | Monday | Tuesday | Wednesday | Thursday | Friday | Saturday,
}

[Flags]
public enum MoonPhaseMask : ushort
{
    None = 0,
    NewMoon = 1 << 0,
    WaxingCrescent = 1 << 1,
    FirstQuarter = 1 << 2,
    WaxingGibbous = 1 << 3,
    FullMoon = 1 << 4,
    WaningGibbous = 1 << 5,
    LastQuarter = 1 << 6,
    WaningCrescent = 1 << 7,
    All = NewMoon | WaxingCrescent | FirstQuarter | WaxingGibbous | FullMoon |
          WaningGibbous | LastQuarter | WaningCrescent,
}

public static class GameCalendar
{
    /// <summary>Fixed lunar month length used by the player calendar (4 weeks × 7 days).</summary>
    public const int CycleLengthDays = 28;

    public static WeekdayMask ToMask(DayOfWeek dayOfWeek) =>
        (WeekdayMask)(1 << (int)dayOfWeek);

    public static MoonPhaseMask ToMask(MoonPhase phase) =>
        (MoonPhaseMask)(1 << (int)phase);

    /// <summary>Normalizes configured cycle length to the fixed 28-day lunar month.</summary>
    public static int NormalizeCycleLength(int cycleLengthDays) => CycleLengthDays;

    /// <summary>
    /// The week (and therefore every 28-day cycle) starts on Sunday. The stored anchor date may fall on any
    /// weekday (the default 2000-01-01 is a Saturday), so cycles are counted from the Sunday on or before it.
    /// Every cycle-day and moon-phase calculation goes through this, so the server, client, editor, calendar
    /// occasions and lessons all agree.
    /// </summary>
    public static DateTime GetCycleAnchor(DateTime anchorDate) =>
        anchorDate.Date.AddDays(-(int)anchorDate.Date.DayOfWeek);

    /// <summary>
    /// Day of the lunar cycle in <c>1..cycleLength</c>. Day 1 is always a Sunday (see <see cref="GetCycleAnchor"/>).
    /// </summary>
    public static int GetCycleDay(DateTime gameTime, DateTime anchorDate, int cycleLengthDays = CycleLengthDays)
    {
        cycleLengthDays = NormalizeCycleLength(cycleLengthDays);
        var elapsedDays = (gameTime.Date - GetCycleAnchor(anchorDate)).Days;
        return PositiveModulo(elapsedDays, cycleLengthDays) + 1;
    }

    /// <summary>Week inside the cycle in <c>1..4</c> for a 28-day month.</summary>
    public static int GetCycleWeek(int cycleDay, int cycleLengthDays = CycleLengthDays)
    {
        cycleLengthDays = NormalizeCycleLength(cycleLengthDays);
        cycleDay = Math.Clamp(cycleDay, 1, cycleLengthDays);
        return ((cycleDay - 1) / 7) + 1;
    }

    public static string FormatCycleDay(int cycleDay) => $"Dia {Math.Clamp(cycleDay, 1, CycleLengthDays)}";

    public static string FormatCycleWeek(int cycleDay) =>
        $"Semana {GetCycleWeek(cycleDay)}";

    /// <summary>
    /// Returns a date in the same lunar cycle as <paramref name="reference"/> that maps to
    /// <paramref name="cycleDay"/>, preserving the time-of-day from <paramref name="reference"/>.
    /// </summary>
    public static DateTime DateForCycleDay(DateTime reference, DateTime anchorDate, int cycleDay, int cycleLengthDays = CycleLengthDays)
    {
        cycleLengthDays = NormalizeCycleLength(cycleLengthDays);
        cycleDay = Math.Clamp(cycleDay, 1, cycleLengthDays);
        var currentDay = GetCycleDay(reference, anchorDate, cycleLengthDays);
        var delta = cycleDay - currentDay;
        return reference.Date.AddDays(delta).Add(reference.TimeOfDay);
    }

    /// <summary>
    /// Start of the lunar cycle that contains <paramref name="gameTime"/> (cycle day 1 at midnight).
    /// </summary>
    public static DateTime GetCycleStart(DateTime gameTime, DateTime anchorDate, int cycleLengthDays = CycleLengthDays)
    {
        cycleLengthDays = NormalizeCycleLength(cycleLengthDays);
        var day = GetCycleDay(gameTime, anchorDate, cycleLengthDays);
        return gameTime.Date.AddDays(1 - day);
    }

    public static MoonPhase GetMoonPhase(
        DateTime gameTime,
        DateTime anchorDate,
        MoonPhase anchorPhase,
        int cycleLengthDays
    )
    {
        cycleLengthDays = NormalizeCycleLength(cycleLengthDays);
        // anchorPhase is the phase on cycle day 1 (a Sunday).
        var elapsedDays = (gameTime.Date - GetCycleAnchor(anchorDate)).Days;
        var zeroBasedCycleDay = PositiveModulo(elapsedDays, cycleLengthDays);
        var phaseOffset = zeroBasedCycleDay * 8 / cycleLengthDays;
        return (MoonPhase)PositiveModulo((int)anchorPhase + phaseOffset, 8);
    }

    private static int PositiveModulo(int value, int modulus) =>
        ((value % modulus) + modulus) % modulus;
}
