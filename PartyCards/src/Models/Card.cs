namespace PartyCards.Models;

public sealed class Card(string text, CardType type)
{
    public string Text { get; } = text;
    public CardType Type { get; } = type;
}