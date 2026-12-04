using Intersect.Config;

namespace Intersect.GameObjects;

/// <summary>Fire setting from a game time on (brew fire history).</summary>
public partial class PotionFireChange
{
    public DateTime At { get; set; }

    public PotionFireLevel FireLevel { get; set; }
}

/// <summary>
/// Cauldron temperature, computed on demand from the fire history (no tick): from each fire change the temperature
/// approaches that fire's temperature exponentially, <c>T = target + (T0 - target) * e^(-minutes / heatMinutes)</c>.
/// The brew starts at the Off (ambient) temperature. Times are game time; a clock moved back counts as 0 minutes.
/// </summary>
public static class PotionHeat
{
    /// <summary>Fire levels from coldest to hottest (enum values keep the v1 numbering).</summary>
    public static readonly PotionFireLevel[] Order =
        [PotionFireLevel.Off, PotionFireLevel.Low, PotionFireLevel.Medium, PotionFireLevel.High];

    public const int DefaultHeatMinutes = 10;

    public static PotionFireLevel Step(PotionFireLevel level, int delta) =>
        Order[Math.Clamp(Array.IndexOf(Order, level) + delta, 0, Order.Length - 1)];

    public static double TemperatureAt(
        IReadOnlyList<PotionFireChange> fireChanges,
        DateTime at,
        double heatMinutes,
        PotionsOptions? options = null
    )
    {
        options ??= new PotionsOptions();
        var temperature = (double)options.GetFireTemperature(PotionFireLevel.Off);
        // Cauldrons saved before heat existed have 0: use the default inertia.
        var tau = heatMinutes > 0 ? heatMinutes : DefaultHeatMinutes;
        for (var index = 0; index < fireChanges.Count && fireChanges[index].At < at; index++)
        {
            var end = index + 1 < fireChanges.Count && fireChanges[index + 1].At < at ? fireChanges[index + 1].At : at;
            var minutes = Math.Max(0, (end - fireChanges[index].At).TotalMinutes);
            var target = options.GetFireTemperature(fireChanges[index].FireLevel);
            temperature = target + (temperature - target) * Math.Exp(-minutes / tau);
        }

        return temperature;
    }

    /// <summary>One temperature per game minute between <paramref name="from"/> and <paramref name="to"/> (at least one).</summary>
    // shortcut: samples once per game minute, fine for waits of minutes/hours; integrate analytically if waits get very long.
    public static List<double> SampleMinutes(
        IReadOnlyList<PotionFireChange> fireChanges,
        DateTime from,
        DateTime to,
        double heatMinutes,
        PotionsOptions? options = null
    )
    {
        var minutes = Math.Clamp((int)Math.Ceiling((to - from).TotalMinutes), 1, 24 * 60);
        var samples = new List<double>(minutes);
        for (var minute = 0; minute < minutes; minute++)
        {
            samples.Add(TemperatureAt(fireChanges, from.AddMinutes(minute + 0.5), heatMinutes, options));
        }

        return samples;
    }
}
