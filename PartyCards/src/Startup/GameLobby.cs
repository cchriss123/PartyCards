using PartyCards.Interactions;
using PartyCards.Models;
using PartyCards.Networking;

namespace PartyCards.Startup;

public static class GameLobby
{
    public static async Task<IReadOnlyList<Player>> CreatePlayersAsync(
        int botCount,
        IReadOnlyList<NetworkConnection> connections,
        GameNotifier notifier)
    {
        var tasks = connections.Select((connection, id) =>
            CreateNetworkPlayerAsync(id, connection, notifier));

        var networkPlayers = await Task.WhenAll(tasks);
        var players = networkPlayers.ToList();

        for (int i = 0; i < botCount; i++)
        {
            players.Add(CreateBot(players.Count));
        }

        return players;
    }

    private static Player CreateBot(int id)
    {
        return new Player(
            id,
            $"Bot {id + 1}",
            selectIndex: _ => Task.FromResult(0),
            enterText: _ => Task.FromResult("Example text"));
    }

    private static async Task<Player> CreateNetworkPlayerAsync(
        int id, NetworkConnection connection, GameNotifier notifier)
    {
        var networkPlayer = new NetworkPlayer(connection);

        notifier.Subscribe(networkPlayer.SendNotificationAsync);

        var name = await networkPlayer.EnterTextAsync(new TextRequest("Enter your name:", []));

        return new Player(
            id,
            name,
            networkPlayer.SelectIndexAsync,
            networkPlayer.EnterTextAsync);
    }
}