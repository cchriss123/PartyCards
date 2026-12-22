using System.Text;
using PartyCards.Interactions;
using PartyCards.Models;
using SelectionRequest = PartyCards.Interactions.SelectionRequest;

namespace PartyCards.Presentation;

public sealed class ConsoleUi : IGameUi
{
    private string _lastNotificationCards = string.Empty;

    public Task<int> SelectIndexAsync(SelectionRequest request)
    {
        // The judge may have just seen these cards while waiting for submissions.
        var context = FormatContextCards(request.ContextCards);
        if (context != _lastNotificationCards)
            Console.Write(context);

        _lastNotificationCards = string.Empty;
        Console.WriteLine(request.Prompt);
        Console.WriteLine();
        Console.Write(FormatCardOptions(request.CardOptions));
        
        while (true)
        {
            if (int.TryParse(Console.ReadLine(), out int choice)
                && choice > 0
                && choice < request.CardOptions.Count + 1)
            {
                return Task.FromResult(choice - 1);
            }
            Console.WriteLine("Invalid selection. Try again.");
        }
    }

    public Task<string> EnterTextAsync(TextRequest request)
    {
        _lastNotificationCards = string.Empty;
        Console.Write(FormatContextCards(request.ContextCards));
        Console.WriteLine(request.Prompt);

        while (true)
        {
            var input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input))
            {
                return Task.FromResult(input);
            }
            Console.WriteLine("Please enter some text.");
        }
    }
    
    private static string FormatContextCards(IReadOnlyList<Card> cards)
    {
        if (cards.Count == 0)
            return string.Empty;

        var builder = new StringBuilder();

        builder.AppendLine("========================================");

        foreach (var card in cards)
        {
            builder.AppendLine($"  * {card.Text}");
        }

        builder.AppendLine("========================================");

        return builder.ToString();
    }
    
    private static string FormatCardOptions(IReadOnlyList<Card> cards)
    {
        var builder = new StringBuilder();

        for (int i = 0; i < cards.Count; i++)
        {
            builder.AppendLine($"{i + 1}. {cards[i].Text}");
        }

        return builder.ToString();
    }
    
    public void ShowWarning(string message)
    {
        Console.WriteLine($"Warning: {message}");
    }
    
    public void ShowNotification(GameNotification notification)
    {
        Console.WriteLine();
        Console.WriteLine(notification.Message);
        _lastNotificationCards = FormatContextCards(notification.ContextCards);
        Console.Write(_lastNotificationCards);
    }
    
    public GameNotification CreateGameSummary(
        GameState state, Func<Player, int> getScore)
    {
        var scores = state.Players.Select(player =>
            $"{player.Name}: {getScore(player)} points");

        var message = $"""
                       Game finished after {state.RoundNumber} rounds.
                       {string.Join(Environment.NewLine, scores)}
                       """;

        return new GameNotification(message, []);
    }
    
}