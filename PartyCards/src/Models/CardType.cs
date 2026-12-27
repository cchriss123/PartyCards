namespace PartyCards.Models;

public sealed record CardType(string Name)
{
    public static CardType Red { get; } = new("Red");
    public static CardType Green { get; } = new("Green");
    public static CardType White { get; } = new("White");
    public static CardType Black { get; } = new("Black");
}