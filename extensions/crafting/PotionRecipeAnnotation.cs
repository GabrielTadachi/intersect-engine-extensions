namespace Intersect.GameObjects;

/// <summary>
/// A handwritten shortcut for a potion recipe: its own full step list (swapped, removed or extra steps, fewer
/// portions, shorter boils, wider tolerances). Brewing it is the only way to the exceptional tier. It never skips
/// the recipe's availability requirements.
/// </summary>
public partial class PotionRecipeAnnotation
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;

    /// <summary>Margin note shown in the Potion Book.</summary>
    public string Text { get; set; } = string.Empty;

    public List<PotionRecipeStep> Steps { get; set; } = [];
}
