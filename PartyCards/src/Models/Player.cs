using PartyCards.Controllers;

namespace PartyCards.Models;

public sealed class Player(int id, string name, IPlayerController controller) 
{
    

    public IReadOnlyList<Card> AwardedCards => _awardedCards.AsReadOnly();


    
    private readonly List<Card> _hand = [];
    private readonly List<Card> _awardedCards = [];
    public IPlayerController Controller { get; } = controller;
    

    public int Id { get; } = id;
    public string Name { get; } = name;

    public IReadOnlyList<Card> Hand => _hand.AsReadOnly();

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