namespace Intersect.GameObjects;

/// <summary>How a recipe reacts to a dirty cauldron (dirt above <see cref="PotionRecipeDescriptor.MaxDirt"/>).</summary>
public enum PotionDirtMode
{
    Ignore = 0,

    /// <summary>Each level above the limit costs <c>Potions.DirtQualityPenalty</c> quality points.</summary>
    Penalty = 1,

    /// <summary>Any dirt above the limit fails the brew.</summary>
    Fatal = 2,
}
