using Intersect.GameObjects;
using Intersect.Framework.Core.GameObjects.Calendar;
using Intersect.Config;

static void Check(bool condition, string name)
{
    if (!condition) throw new Exception(name);
    Console.WriteLine("PASS: " + name);
}
var anchor = new DateTime(2000, 1, 2);
Check(GameCalendar.GetCycleDay(anchor.AddDays(-1), anchor) == 28, "Calendar negative wrap");
Check(GameCalendar.GetCycleDay(anchor.AddDays(28), anchor) == 1, "Calendar positive wrap");
Check(GameCalendar.GetMoonPhase(anchor.AddDays(14), anchor, MoonPhase.NewMoon, 28) == MoonPhase.FullMoon, "Full moon");
Check(PotionMastery.Mastered.MaxBatch() == 3, "Mastery batch");
Check(new PotionsOptions().GetMastery(30) == PotionMastery.Mastered, "Mastery threshold");
Check(PotionMinigame.Score(PotionActionType.Weigh, 2500, false, new[] {0, 2500}, null, 2500) == 100, "Perfect weighing");
Check(PotionMinigame.Score(PotionActionType.Weigh, 2500, false, new[] {0, 2500}, null, 2000) == null, "Invalid elapsed time");
var changes = new List<PotionFireChange> { new() { At = anchor, FireLevel = PotionFireLevel.High } };
Check(Math.Abs(PotionHeat.TemperatureAt(changes, anchor.AddMinutes(10), 10) - (100 - 80 / Math.E)) < 0.001, "Thermal inertia");
var step = new PotionRecipeStep { FromHour = 22, ToHour = 4 };
Check(step.SkyAllows(anchor.AddHours(23), anchor, MoonPhase.NewMoon), "Night window");
Check(!step.SkyAllows(anchor.AddHours(12), anchor, MoonPhase.NewMoon), "Outside night window");
