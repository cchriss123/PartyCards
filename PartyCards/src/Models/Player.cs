using PartyCards.Interactions;

namespace PartyCards.Models;

public sealed class Player(int id, string name, PlayerInteraction interaction)
{
    private readonly List<Card> _hand = [];
    private readonly List<Card> _awardedCards = [];

    public int Id { get; } = id;
    public string Name { get; } = name;

    public PlayerInteraction Interaction { get; } = interaction;

    public IReadOnlyList<Card> Hand => _hand.AsReadOnly();
    public IReadOnlyList<Card> AwardedCards => _awardedCards.AsReadOnly();

    public void AddCardToHand(Card card)
    {
        _hand.Add(card);
    }

    public bool RemoveCardFromHand(Card card)
    {
        return _hand.Remove(card);
    }

    public void AwardCard(Card card)
    {
        _awardedCards.Add(card);
    }
}