# PartyCards

PartyCards is a .NET 10 console game for 4–10 players. The host counts as one human. Bots can fill any remaining seats.

## Build, test and run

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) for Windows or macOS. Run these commands in the directory containing `PartyCards.slnx`.

```sh
dotnet build
dotnet test
dotnet run --project PartyCards --no-build
```

## Start a game

- **Host** asks for the number of humans, bots and the game variant. For a solo game with three bots, accept the default counts.
- **Join** connects to an existing host. Press Enter for localhost or enter the host's address. To try two human players on one computer, start a host with two humans and two bots, then run the same command in another terminal and choose Join.
- **Simulate** plays a complete game using bots and prints the final scores.

Players can enter their names while others connect. The lobby waits for all expected players with no registration timeout. If someone leaves during registration, the host may need to press Ctrl+C and restart the game.

The host listens on TCP port 2048. Games with one human listen only on the local computer. With multiple humans, other devices that can reach the host on that port can join while seats are open.

## Variants

- **Apples to Apples** uses one green prompt and one red answer per player.
- **Two-for-One Apples** uses two green prompts and awards both to the winner.
- **Apple's Eye View** lets the player to the judge's left choose a perspective for the judge.
- **Bad Harvest** lets everyone replace three cards after each full judge rotation.
- **Cards Against Humanity** uses ten-card hands. Choose white cards in reading order. The judge sees each completed answer as one option.

## Card sources

The red and green decks come from the course materials. The black and white decks are adapted from Cards Against Humanity, Print & Play 2.4 (2022), pages 3–32. Each card is on its own line and each blank uses six underscores. These two decks are distributed under [CC BY-NC-SA 2.0](https://creativecommons.org/licenses/by-nc-sa/2.0/).
