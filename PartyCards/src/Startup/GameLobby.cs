using PartyCards.PlayerInteractions;
using PartyCards.Models;
using PartyCards.Networking;
using PartyCards.PlayerControllers;

namespace PartyCards.Startup;

public static class GameLobby
{
    public static async Task<IReadOnlyList<Player>> CreatePlayersAsync(
        GameServer server, int botCount, int humanCount)
    {
        var registrations = new List<Task<Player>>();

        for (int id = 0; id < humanCount; id++)
        {
            var connection = await server.AcceptConnectionAsync();

            // Let this player enter a name while we accept the next connection.
            registrations.Add(CreateNetworkPlayerAsync(id, connection));
        }

        server.StopAcceptingConnections();

        var networkPlayers = await Task.WhenAll(registrations);
        var players = networkPlayers.ToList();
        players.AddRange(CreateBots(botCount, players.Count));

        return players;
    }

    public static IReadOnlyList<Player> CreateBots(int botCount, int firstId = 0)
    {
        return
        [
            ..Enumerable.Range(firstId, botCount)
                .Select(id => new Player(id, $"Bot {id + 1}", new BotPlayerController()))
        ];
    }

    private static async Task<Player> CreateNetworkPlayerAsync(
        int id, NetworkConnection connection)
    {
        var interaction = new NetworkPlayerController(connection);
        var name = await interaction.EnterTextAsync(new TextRequest("Enter your name:", []));

        await interaction.SetStatusAsync("Waiting for other players to register...");

        return new Player(id, name, interaction);
    }
}