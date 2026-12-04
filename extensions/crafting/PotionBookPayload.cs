namespace Intersect.GameObjects;

/// <summary>Potion Book sent to the client: only recipes (and annotations) the player knows.</summary>
public partial class PotionBookPayload
{
    /// <summary>True when the player asked to open the book; false for a refresh after learning something.</summary>
    public bool OpenWindow { get; set; }

    public List<PotionBookRecipe> Recipes { get; set; } = [];
}

public partial class PotionBookRecipe
{
    public Guid RecipeId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Folder { get; set; } = string.Empty;

    public Guid ResultItemId { get; set; }

    public Guid GoodResultItemId { get; set; }

    public Guid ExceptionalResultItemId { get; set; }

    public int Quantity { get; set; }

    public Guid BottleItemId { get; set; }

    public int BottleQuantity { get; set; }

    public int MatureGameMinutes { get; set; }

    public Guid MatureVesselItemId { get; set; }

    public bool RequiresCleanCauldron { get; set; }

    public List<PotionRecipeStep> Steps { get; set; } = [];

    public int SuccessfulBrews { get; set; }

    public int BestQuality { get; set; }

    /// <summary>Valid brews (good quality or better, outside routine mode) that count toward mastery.</summary>
    public int MasteryBrews { get; set; }

    public PotionMastery Mastery { get; set; } = PotionMastery.Learned;

    /// <summary>Valid brews needed for the next mastery; 0 once Expert.</summary>
    public int NextMasteryBrews { get; set; }

    /// <summary>Game time of the last successful brew; null = never brewed.</summary>
    public DateTime? LastBrewedAt { get; set; }

    public List<PotionRecipeAnnotation> Annotations { get; set; } = [];
}
