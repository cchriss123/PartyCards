using System.Text;
using PartyCards.Models;
using PartyCards.PlayerInteractions;

namespace PartyCards.GamePresentation;

public sealed class ConsoleUi : IGameUi
{
    private string _lastNotificationCards = string.Empty;
    private bool _statusVisible;

    public void SetStatus(string? message)
    {
        if (_statusVisible)
        {
            // Move the cursor to the start of the line and clear the previous status.
            Console.Write("\r\u001b[2K");
            _statusVisible = false;
        }

        if (string.IsNullOrWhiteSpace(message))
            return;

        if (Console.IsOutputRedirected || Environment.GetEnvironmentVariable("TERM") == "dumb")
        {
            Console.WriteLine(message);
            return;
        }

        // Leave the last column unused to prevent the terminal from wrapping.
        int width = Console.WindowWidth - 1;
        if (width < 1)
        {
            Console.WriteLine(message);
            return;
        }

        Console.Write(message.Length > width ? message[..width] : message);
        _statusVisible = true;
    }

    public Task<IReadOnlyList<int>> SelectIndexesAsync(SelectionRequest request)
    {
        request.ValidateSelectionCount();

        // The judge may have just seen these cards while waiting for submissions.
        var context = FormatContextCards(request.ContextCards);
        if (context != _lastNotificationCards)
            Console.Write(context);

        _lastNotificationCards = string.Empty;
        Console.WriteLine(request.Prompt);
        Console.WriteLine();
        Console.Write(FormatCardOptions(request.CardOptions));

        var indexes = new List<int>();

        while (indexes.Count < request.SelectionCount)
        {
            if (request.SelectionCount > 1)
                Console.Write($"Card {indexes.Count + 1} of {request.SelectionCount}: ");

            var input = Console.ReadLine() ?? throw new EndOfStreamException("Console input closed.");

            if (!int.TryParse(input, out int choice) || choice < 1 || choice > request.CardOptions.Count)
            {
                Console.WriteLine("Invalid selection. Try again.");
                continue;
            }

            var index = choice - 1;
            if (indexes.Contains(index))
            {
                Console.WriteLine("You already selected that card. Choose another.");
                continue;
            }

            indexes.Add(index);
        }

        return Task.FromResult<IReadOnlyList<int>>(indexes);
    }

    public async Task<string> EnterTextAsync(
        TextRequest request, CancellationToken cancellationToken = default)
    {
        _lastNotificationCards = string.Empty;
        Console.Write(FormatContextCards(request.ContextCards));
        Console.WriteLine(request.Prompt);

        while (true)
        {
            var input = await ConsoleInput.ReadLineAsync(cancellationToken)
                ?? throw new EndOfStreamException("Console input closed.");

            if (!string.IsNullOrWhiteSpace(input))
                return input;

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

    public void ShowGameInfo(GameInfo info)
    {
        var builder = new StringBuilder();

        builder.AppendLine();
        builder.Append($"Game: {info.Variant.Name}");
        if (info.Variant.UsePlayerVoting)
            builder.Append(" (everyone votes)");

        builder.AppendLine();
        builder.AppendLine($"{info.Variant.Description}.");
        builder.AppendLine($"Players: {info.PlayerCount}");

        Console.Write(builder.ToString());
    }

    public void ShowGameResult(GameResult result)
    {
        Console.WriteLine($"""

            ========================================
            Game finished after {result.RoundCount} rounds.
            ========================================
            """);

        foreach (var score in result.Scores)
        {
            Console.WriteLine($"{score.Name}: {score.Score} points");
        }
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
}
