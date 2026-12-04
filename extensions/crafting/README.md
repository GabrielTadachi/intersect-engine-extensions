# Interactive crafting

Adapted from IMB's MIT-licensed shared framework. Includes gesture scoring, action types, mastery thresholds, thermal inertia, timed recipe steps, sky-window checks, annotations and recipe-book data models.

`PotionMinigame.Score` returns null for invalid input or a score from 0 to 100. The host server must enforce challenge identity, elapsed time, inventory consumption and replay protection. `PotionHeat.TemperatureAt` computes temperature from chronological fire changes; `SampleMinutes` is capped at 1440 samples. `PotionRecipeStep.SkyAllows` accepts explicit calendar parameters and supports midnight wrapping. `PotionBookPayload` is a data model, not a persistence service.

Build using the root .NET 8 project. Existing engine callers must adapt to the explicit calendar arguments and supply item lookup externally. No engine integration is claimed.
