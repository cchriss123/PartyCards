namespace PartyCards.Interactions;

public sealed class BotInteraction : IPlayerInteraction
{
    public Task<int> SelectIndexAsync(SelectionRequest request)
        => Task.FromResult(0);

    public Task<string> EnterTextAsync(TextRequest request)
        => Task.FromResult("Example text");

    // The basic bot makes decisions without tracking game feedback.
    public Task NotifyAsync(GameNotification notification)
        => Task.CompletedTask;

    public Task ShowGameResultAsync(GameResult result)
        => Task.CompletedTask;

    public Task SetStatusAsync(string message)
        => Task.CompletedTask;
}