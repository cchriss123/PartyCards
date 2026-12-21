using PartyCards.Models.Interactions;

namespace PartyCards.Models;

public sealed class Player(
    int id,
    string name,
    Func<SelectionRequest, Task<int>> selectIndex,
    Func<TextRequest, Task<string>> enterText
    )
{
    private readonly List<Card> _hand = [];
    private readonly List<Card> _awardedCards = [];

    public int Id { get; } = id;
    public string Name { get; } = name;

    public Func<SelectionRequest, Task<int>> SelectIndexAsync { get; } = selectIndex;

    public Func<TextRequest, Task<string>> EnterTextAsync { get; } = enterText;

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