using System.Net.Sockets;
using System.Text.Json;
using PartyCards.GamePresentation;
using PartyCards.Startup;

namespace PartyCards;

public static class Program
{
    public static async Task Main()
    {
        IGameUi ui = new ConsoleUi();

        while (true)
        {
            try
            {
                switch (StartupMenu.ChooseMode())
                {
                    case StartupMode.Host:
                    {
                        int humanCount = StartupMenu.ReadHumanCount();
                        int botCount = StartupMenu.ReadBotCount(humanCount);
                        var variant = StartupMenu.ChooseVariant();

                        await GameRunner.RunHostAsync(botCount, humanCount, variant, ui);
                        break;
                    }

                    case StartupMode.Join:
                    {
                        var address = StartupMenu.ReadHostAddress();

                        await GameRunner.JoinGameAsync(address, ui);
                        break;
                    }

                    case StartupMode.Simulate:
                    {
                        int botCount = StartupMenu.ReadBotCount(humanCount: 0);
                        var variant = StartupMenu.ChooseVariant();

                        await GameRunner.RunBotGameAsync(botCount, variant, ui);
                        break;
                    }

                    case StartupMode.Exit:
                        return;
                }

                StartupMenu.WaitForReturn();
            }
            catch (OperationCanceledException)
            {
                return;
            }
            catch (SocketException error) when (error.SocketErrorCode == SocketError.AddressAlreadyInUse)
            {
                ui.ShowWarning($"Port {GameRunner.Port} is already in use. Try joining the existing game.");
            }
            catch (Exception error) when (error is IOException or SocketException
                                         or TimeoutException or JsonException
                                         or InvalidDataException)
            {
                ui.ShowWarning($"{error.Message} Returning to the main menu...");
            }
        }
    }
}