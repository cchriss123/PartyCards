namespace PartyCards.Models;

public enum GameVariantId
{
    ApplesToApples = 1,
    TwoForOneApples = 2,
    ApplesEyeView = 3,
    BadHarvest = 4,
    CardsAgainstHumanity = 5
}

public sealed record GameVariant(
    GameVariantId Id,
    string Name,
    string Description,
    bool UsePlayerVoting = false)
{
    public static IReadOnlyList<GameVariant> All { get; } =
    [
        new(GameVariantId.ApplesToApples, "Apples to Apples",
            "Match one red card to the green card"),

        new(GameVariantId.TwoForOneApples, "Two-for-One Apples",
            "Match one red card to both green cards"),

        new(GameVariantId.ApplesEyeView, "Apple's Eye View",
            "Choose from a different perspective each round"),

        new(GameVariantId.BadHarvest, "Bad Harvest",
            "Discard and replace three cards after each full judge rotation"),

        new(GameVariantId.CardsAgainstHumanity, "Cards Against Humanity",
            "Complete the black card with one or more white cards")
    ];
}
