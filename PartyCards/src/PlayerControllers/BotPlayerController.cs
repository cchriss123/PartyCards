using PartyCards.PlayerInteractions;

namespace PartyCards.PlayerControllers;

public sealed class BotPlayerController : IPlayerController
{
    private static readonly string[] Perspectives =
    [
        "a suspicious house cat",
        "a time traveller from the Middle Ages",
        "a pirate captain",
        "a very tired teacher",
        "a five-year-old astronaut",
        "a confused tourist"
    ];

    public Task<IReadOnlyList<int>> SelectIndexesAsync(SelectionRequest request)
    {
        request.ValidateSelectionCount();

        return Task.FromResult<IReadOnlyList<int>>(
            [.. Enumerable.Range(0, request.SelectionCount)]);
    }

    public Task<string> EnterTextAsync(TextRequest request)
        => Task.FromResult(Perspectives[Random.Shared.Next(Perspectives.Length)]);

    // The basic bot makes decisions without tracking game feedback.
    public Task NotifyAsync(GameNotification notification)
        => Task.CompletedTask;

    public Task ShowGameResultAsync(GameResult result)
        => Task.CompletedTask;

    public Task SetStatusAsync(string message)
        => Task.CompletedTask;
}
