namespace PartyCards.Interactions;


public sealed class GameNotifier
{
    private readonly List<Func<GameNotification, Task>> _observers = [];

    public void Subscribe(Func<GameNotification, Task> observer)
    {
        _observers.Add(observer);
    }

    public Task NotifyAsync(GameNotification notification)
    {
        var tasks = _observers.Select(observer => observer(notification));

        return Task.WhenAll(tasks);
    }
}