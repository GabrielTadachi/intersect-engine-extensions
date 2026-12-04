namespace Intersect.GameObjects;

public static class PotionMinigame
{
    public const int TimeoutMs = 15000;
    public const int GestureMs = 4500;
    public const int TurnMs = 2400;
    public const int SampleIntervalMs = 25;
    public const int MaxSamples = GestureMs / SampleIntervalMs + 1;

    public const int CutMarks = 3;

    public static int Delta(int from, int to) => (to - from + 540) % 360 - 180;

    /// <summary>Server-drawn target of a challenge: pour/weigh release time, or the cut rhythm (ms between marks).</summary>
    public static int RollTarget(PotionActionType action) => action switch
    {
        PotionActionType.AddIngredient or PotionActionType.Weigh => Random.Shared.Next(2000, 3201),
        PotionActionType.Cut => Random.Shared.Next(900, 1301),
        _ => 0,
    };

    public static int? Score(PotionActionType action, int target, bool keyboard, int[]? times, int[]? angles, long elapsed)
    {
        if (times is not { Length: >= 2 and <= MaxSamples } || times[0] != 0 ||
            elapsed > TimeoutMs || times[^1] > elapsed || times[^1] > GestureMs || times[^1] < 100)
        {
            return null;
        }

        if (action == PotionActionType.Crush)
        {
            // The pestle may turn either way.
            return Score(PotionActionType.StirClockwise, target, keyboard, times, angles, elapsed) ??
                   Score(PotionActionType.StirCounterClockwise, target, keyboard, times, angles, elapsed);
        }

        if (action == PotionActionType.Cut)
        {
            // First press starts the board; one press per mark at target, 2*target, 3*target ms.
            if (times.Length != CutMarks + 1 || angles != null || target is < 900 or > 1300)
            {
                return null;
            }

            var cutError = 0;
            for (var i = 1; i < times.Length; i++)
            {
                if (times[i] - times[i - 1] < 150)
                {
                    return null;
                }

                cutError += Math.Abs(times[i] - i * target);
            }

            return Math.Max(0, 100 - cutError / CutMarks / 5);
        }

        if (action is PotionActionType.AddIngredient or PotionActionType.Weigh)
        {
            return times.Length == 2 && angles == null && target is >= 2000 and <= 3200
                ? Math.Max(0, 100 - Math.Abs(times[1] - target) / 10)
                : null;
        }

        if (action is not (PotionActionType.StirClockwise or PotionActionType.StirCounterClockwise) ||
            angles == null || angles.Length != times.Length || angles.Any(angle => angle is < 0 or >= 360) ||
            (keyboard ? times.Length != 5 : times.Length < 12))
        {
            return null;
        }

        var direction = action == PotionActionType.StirClockwise ? 1 : -1;
        var travel = 0;
        var penalty = keyboard ? 0 : Math.Abs(times[^1] - TurnMs);
        for (var i = 1; i < times.Length; i++)
        {
            if (times[i] <= times[i - 1] || times[i] > GestureMs)
            {
                return null;
            }

            var dt = times[i] - times[i - 1];
            var delta = Delta(angles[i - 1], angles[i]) * direction;
            if (keyboard ? dt < 150 || delta != 90 : dt is < SampleIntervalMs or > 250 || Math.Abs(delta) > Math.Min(80, 6 + dt / 2))
            {
                return null;
            }

            travel += delta;
            penalty += keyboard ? Math.Abs(dt - TurnMs / 4) : Math.Max(0, -delta * 10);
        }

        var error = Math.Abs(travel - 360);
        return error > 45 ? null : Math.Clamp(100 - penalty / 15 - error / 2, 0, 100);
    }
}
