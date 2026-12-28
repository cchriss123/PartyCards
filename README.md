# PartyCards

A console card game for 4–10 players. Play Apples to Apples or one of four variants with friends, bots, or both.

## Build and run

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) for Windows or macOS. From the folder containing `PartyCards.slnx`, run

```sh
dotnet build
dotnet run --project PartyCards --no-build
```

- **Host** a game and count yourself as a human player. Accept the defaults to play against three bots.
- **Join** a game using the host’s IP address or hostname. On the same computer, run the game in another terminal and press Enter for `localhost`. The game uses TCP port 2048.
- **Simulate** a game with bots and view the final scores.

## Tests

Run `dotnet test` for the full suite or `dotnet test --filter "Suite=StandardRules"` for rules 1–15.

## Card sources

Red and green cards come from the course materials. Black and white cards are adapted from *Cards Against Humanity, Print & Play 2.4* (2022), pages 3–32, under [CC BY-NC-SA 2.0](https://creativecommons.org/licenses/by-nc-sa/2.0/).
