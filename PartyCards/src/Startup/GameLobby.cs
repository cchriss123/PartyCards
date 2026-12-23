using PartyCards.Interactions;
using PartyCards.Models;
using PartyCards.Networking;

namespace PartyCards.Startup;

public static class GameLobby
{
    public static async Task<IReadOnlyList<Player>> CreatePlayersAsync(
        int botCount,
        IReadOnlyList<NetworkConnection> connections)
    {
        var tasks = connections.Select((connection, id) =>
            CreateNetworkPlayerAsync(id, connection));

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
        var interaction = new PlayerInteraction(
            SelectIndexAsync: _ => Task.FromResult(0),
            EnterTextAsync: _ => Task.FromResult("Example text"),
            NotifyAsync: _ => Task.CompletedTask,
            ShowGameResultAsync: _ => Task.CompletedTask,
            SetStatusAsync: _ => Task.CompletedTask);

        return new Player(id, $"Bot {id + 1}", interaction);
    }

    private static async Task<Player> CreateNetworkPlayerAsync(
        int id, NetworkConnection connection)
    {
        var networkPlayer = new NetworkPlayer(connection);
        var interaction = new PlayerInteraction(
            networkPlayer.SelectIndexAsync,
            networkPlayer.EnterTextAsync,
            networkPlayer.SendNotificationAsync,
            networkPlayer.SendGameResultAsync,
            networkPlayer.SendStatusAsync);

        var name = await interaction.EnterTextAsync(new TextRequest("Enter your name:", []));

        await interaction.SetStatusAsync("Waiting for other players to register...");

        return new Player(id, name, interaction);
    }
}