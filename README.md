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

## Choosing a winner

In Host or Simulate, choose a game variant, then select **1. Judge decides** or **2. Everyone votes**. Press Enter at both prompts for Apples to Apples with a judge. Guests receive the host's choice automatically.

In a voting game, everyone submits an answer, including the rotating judge. Each player votes once for another player's answer. The answer with the most votes wins, even without an absolute majority. The judge breaks ties between the leaders. If the judge's answer is tied for first, the game chooses randomly among the tied answers.

## Variants

- **Apples to Apples** uses one green prompt and one red answer per player.
- **Two-for-One Apples** uses two green prompts and awards both to the winner.
- **Apple's Eye View** lets the player to the judge's left choose a perspective for the judge. In a voting game everyone uses that perspective.
- **Bad Harvest** lets everyone replace three cards after each full judge rotation.
- **Cards Against Humanity** uses ten-card hands. Choose white cards in reading order. Each completed answer appears as one option. When the white deck runs out, the game reshuffles played white cards.

## How voting works

Each game has one ID. `StartupMenu` sets `UsePlayerVoting` on a copy of the selected variant. `GameRunner` passes the ID and the voting choice to `RuleSetFactory.Create`. The factory uses the judge rules by default and calls `CreateVotingRuleSet` when everyone votes.

For example, `ApplesEyeViewRoundActions.GetWinnerByVoteAsync` asks for a perspective, then calls `StandardRoundActions.GetWinnerByVoteAsync`. Each variant pairs the displayed answers with their original submissions. `PlayerVoting` removes the voter's own entry and maps the chosen index back to the original submission. Identical answers can receive separate votes.

The server requests all votes concurrently and counts them after everyone responds. The existing winner phase awards the prompt cards and announces the result.

## Card sources

The red and green decks come from the course materials. The black and white decks are adapted from Cards Against Humanity, Print & Play 2.4 (2022), pages 3–32. Each card is on its own line and each blank uses six underscores. These two decks are distributed under [CC BY-NC-SA 2.0](https://creativecommons.org/licenses/by-nc-sa/2.0/).
