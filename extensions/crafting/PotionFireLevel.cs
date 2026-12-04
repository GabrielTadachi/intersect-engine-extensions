namespace Intersect.GameObjects;

public enum PotionFireLevel : byte
{
    Low = 0,

    Medium = 1,

    High = 2,

    /// <summary>Fire out: the cauldron cools to ambient temperature. Numbered last to keep v1 values.</summary>
    Off = 3,
}
