# Interactive crafting

The source files in this directory are extracted from IMB's Intersect.Framework.Core potion subsystem. They preserve the original namespace and API.

- PotionActionType: crafting action identifiers.
- PotionMastery: mastery levels and batch-size limits.
- PotionMinigame: timing and angular gesture validation and scoring, including keyboard input.

The scoring function returns null for invalid input and a score from 0 to 100 otherwise. The server must independently enforce challenge identity, elapsed time, inventory consumption and replay protection; gesture validation alone does not establish trust.

These files require a modern C# runtime (Random.Shared and Math.Clamp) and System/LINQ imports or implicit usings. No engine integration or build verification is claimed.
