using PartyCards.PlayerInteractions;

namespace PartyCards.PlayerControllers;

public sealed class BotPlayerController : IPlayerController
{
    public Task<IReadOnlyList<int>> SelectIndexesAsync(SelectionRequest request)
    {
        request.ValidateSelectionCount();

        return Task.FromResult<IReadOnlyList<int>>(
            [.. Enumerable.Range(0, request.SelectionCount)]);
    }

    public Task<string> EnterTextAsync(TextRequest request)
        => Task.FromResult("a bot that always picks the first card");

    // The basic bot makes decisions without tracking game feedback.
    public Task NotifyAsync(GameNotification notification)
        => Task.CompletedTask;

    public Task ShowGameInfoAsync(GameInfo info)
        => Task.CompletedTask;

    public Task ShowGameResultAsync(GameResult result)
        => Task.CompletedTask;

    public Task SetStatusAsync(string message)
        => Task.CompletedTask;
}