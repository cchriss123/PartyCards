namespace PartyCards.Models;
using System.Runtime.InteropServices;

public sealed class Deck(IEnumerable<Card> cards)
{
    private readonly List<Card> _cards = [.. cards];

    public int Count => _cards.Count;

    public void Shuffle()
    {
        Random.Shared.Shuffle(CollectionsMarshal.AsSpan(_cards));
    }

    public Card Draw()
    {
        if (_cards.Count == 0)
            throw new InvalidOperationException("The deck is empty.");

        int lastIndex = _cards.Count - 1;
        var card = _cards[lastIndex];
        _cards.RemoveAt(lastIndex);

        return card;
    }
}