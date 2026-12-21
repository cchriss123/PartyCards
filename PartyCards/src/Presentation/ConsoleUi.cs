using System.Text;
using PartyCards.Models;
using PartyCards.Models.Interactions;
using SelectionRequest = PartyCards.Models.Interactions.SelectionRequest;

namespace PartyCards.Presentation;

public sealed class ConsoleUi : IGameUi
{
    public Task<int> SelectIndexAsync(SelectionRequest request)
    {
        Console.WriteLine(FormatContextCards(request.ContextCards));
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
        Console.WriteLine(FormatContextCards(request.ContextCards));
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
        builder.AppendLine($"ContextCards card{(cards.Count == 1 ? "" : "s")}:");

        foreach (var card in cards)
        {
            builder.AppendLine($"  * {card.Text}");
        }

        builder.Append("========================================");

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
        Console.WriteLine(notification.Message);

        if (notification.ContextCards.Count > 0)
        {
            Console.WriteLine(FormatContextCards(notification.ContextCards));
        }
    }
}