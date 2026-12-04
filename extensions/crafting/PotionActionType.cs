namespace Intersect.GameObjects;

public enum PotionActionType : byte
{
    AddIngredient = 0,

    Boil = 1,

    StirClockwise = 2,

    StirCounterClockwise = 3,

    /// <summary>Preparation (mortar): grind an ingredient into another item. Only in one-step preparation recipes.</summary>
    Crush = 4,

    /// <summary>Preparation (knife and board): cut an ingredient into another item.</summary>
    Cut = 5,

    /// <summary>Preparation (brass scale): weigh out a portion of an ingredient.</summary>
    Weigh = 6,

    /// <summary>
    /// Cauldron step: leave the cauldron under the open sky (outdoor map) for game minutes. The step's moon phases and
    /// hours are judged minute by minute; leaving the cauldron's map ends the exposure.
    /// </summary>
    Expose = 7,
}
