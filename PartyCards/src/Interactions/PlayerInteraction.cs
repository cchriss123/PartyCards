namespace PartyCards.Interactions;

public sealed record PlayerInteraction(
    Func<SelectionRequest, Task<int>> SelectIndexAsync,
    Func<TextRequest, Task<string>> EnterTextAsync,
    Func<GameNotification, Task> NotifyAsync,
    Func<GameResult, Task> ShowGameResultAsync,
    Func<string, Task> SetStatusAsync);