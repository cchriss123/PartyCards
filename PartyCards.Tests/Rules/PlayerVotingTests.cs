using PartyCards.Models;
using PartyCards.Phases;
using PartyCards.PlayerControllers;
using PartyCards.PlayerInteractions;
using PartyCards.Rules.Standard;
using PartyCards.Startup;

namespace PartyCards.Tests.Rules;

public class PlayerVotingTests
{
    [Theory]
    [InlineData(GameVariantId.ApplesToApples)]
    [InlineData(GameVariantId.TwoForOneApples)]
    [InlineData(GameVariantId.ApplesEyeView)]
    [InlineData(GameVariantId.BadHarvest)]
    [InlineData(GameVariantId.CardsAgainstHumanity)]
    public async Task EveryoneSubmitsAndVotesOnceForAnotherPlayer(GameVariantId variant)
    {
        // With the voter's own entry removed, these votes are B, C, B, A.
        var voters = new[] { new Voter(0), new Voter(1), new Voter(1), new Voter(0) };
        var players = CreatePlayers(voters);
        bool cah = variant == GameVariantId.CardsAgainstHumanity;
        var promptType = cah ? CardType.Black : CardType.Green;
        var prompt = new Card(cah ? "______ and ______." : "Bright", promptType);
        var decks = new Dictionary<CardType, Deck>
        {
            [promptType] = new Deck([new Card("Funny", promptType), prompt])
        };

        foreach (var player in players)
        {
            if (cah)
            {
                // All four completed answers have the same text.
                player.AddCardToHand(new Card("Tea.", CardType.White));
                player.AddCardToHand(new Card("Toast.", CardType.White));
            }
            else
            {
                player.AddCardToHand(new Card(player.Name, CardType.Red));
            }
        }

        var state = new GameState(players, decks) { JudgeIndex = 0 };
        var phases = RuleSetFactory.Create(variant, usePlayerVoting: true).Phases;
        await phases.OfType<DrawCardsPhase>().Single().ExecuteAsync(state);
        await phases.OfType<SubmitCardsPhase>().Single().ExecuteAsync(state);

        Assert.Equal(4, state.Submissions.Count);
        Assert.All(players, player => Assert.Empty(player.Hand));

        // Keep the submission order deterministic for the positional votes above.
        await phases.OfType<SelectWinnerPhase>().Single().ExecuteAsync(state);

        for (int i = 0; i < voters.Length; i++)
        {
            var ballot = Assert.Single(voters[i].Ballots);
            Assert.Equal(1, ballot.SelectionCount);
            Assert.Equal(3, ballot.CardOptions.Count);
            if (cah)
                Assert.All(ballot.CardOptions, card => Assert.Equal("Tea and Toast.", card.Text));
            else
                Assert.DoesNotContain(ballot.CardOptions, card => card.Text == players[i].Name);

            Assert.Equal(variant == GameVariantId.ApplesEyeView, voters[i].SawPerspectiveBeforeVote);
        }

        if (variant == GameVariantId.ApplesEyeView)
            Assert.Equal(new[] { 0, 0, 0, 1 }, voters.Select(voter => voter.TextRequests));

        var winner = Assert.Single(players, player => player.AwardedCards.Count > 0);
        Assert.Same(players[1], winner);
        Assert.Equal(variant == GameVariantId.TwoForOneApples ? 2 : 1, winner.AwardedCards.Count);
        Assert.Empty(state.Submissions);

        await phases.OfType<RotateJudgePhase>().Single().ExecuteAsync(state);
        Assert.Same(players[1], state.Judge);
    }

    [Fact]
    public async Task JudgeChoosesOnlyBetweenTiedLeaders()
    {
        // B and C each receive two votes. The judge picks C on the second ballot.
        var judge = new Voter(0, 1);
        var state = VotingState(judge, new Voter(1), new Voter(1), new Voter(2));

        var winner = await StandardRoundActions.GetWinnerByVoteAsync(state);

        Assert.Same(state.Submissions[2], winner);
        Assert.Equal(2, judge.Ballots.Count);
        Assert.Equal(new[] { "B", "C" }, judge.Ballots[1].CardOptions.Select(card => card.Text));
    }

    [Fact]
    public async Task TiedJudgeGetsNoSecondVoteAndOnlyLeadersCanWin()
    {
        var judge = new Voter(0);
        var state = VotingState(judge, new Voter(0), new Voter(0), new Voter(1));

        var winner = await StandardRoundActions.GetWinnerByVoteAsync(state);

        Assert.Single(judge.Ballots);
        Assert.Contains(winner, state.Submissions.Take(2));
    }

    [Fact]
    public async Task AllBallotsAreRequestedBeforeWaitingForTheSlowestVoter()
    {
        var delayed = new TaskCompletionSource<IReadOnlyList<int>>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        var first = new Voter { PendingVote = delayed.Task };
        var voters = new[] { first, new Voter(1), new Voter(1), new Voter(0) };
        var state = VotingState(voters);

        var voting = StandardRoundActions.GetWinnerByVoteAsync(state);

        Assert.All(voters, voter => Assert.Single(voter.Ballots));
        Assert.False(voting.IsCompleted);
        delayed.SetResult([0]);
        Assert.Same(state.Submissions[1], await voting.WaitAsync(TimeSpan.FromSeconds(5)));
    }

    [Fact]
    public async Task WhiteDeckReusesOnlyPlayedCardsWhenTheDrawPileRunsOut()
    {
        var players = GameLobby.CreateBots(10);
        var whiteCards = Enumerable.Range(1, 101)
            .Select(i => new Card($"Answer {i}.", CardType.White)).ToArray();
        var decks = new Dictionary<CardType, Deck>
        {
            [CardType.White] = new Deck(whiteCards),
            [CardType.Black] = new Deck([new Card("______ and ______.", CardType.Black)])
        };

        var state = new GameState(players, decks);
        var rules = RuleSetFactory.Create(GameVariantId.CardsAgainstHumanity, usePlayerVoting: true);
        await rules.SetupAsync(state);
        var heldCards = players.SelectMany(player => player.Hand).ToHashSet();
        var lastUndrawnCard = Assert.Single(whiteCards.Except(heldCards));

        foreach (var phase in rules.Phases)
            await phase.ExecuteAsync(state);

        // Each bot played its first two cards. The first refill uses the last undrawn card.
        Assert.Same(lastUndrawnCard, players[0].Hand[8]);
        Assert.All(players, player => Assert.Equal(10, player.Hand.Count));
        var allCards = players.SelectMany(player => player.Hand).Append(decks[CardType.White].Draw());
        Assert.True(whiteCards.ToHashSet().SetEquals(allCards));
        Assert.Throws<InvalidOperationException>(() => decks[CardType.White].Draw());
    }

    private static Player[] CreatePlayers(Voter[] voters)
    {
        return voters.Select((voter, id) => new Player(id, "ABCD"[id].ToString(), voter)).ToArray();
    }

    private static GameState VotingState(params Voter[] voters)
    {
        var players = CreatePlayers(voters);
        var state = new GameState(players, new Dictionary<CardType, Deck>()) { JudgeIndex = 0 };

        foreach (var player in players)
            state.Submissions.Add(new CardSubmission(player, [new Card(player.Name, CardType.Red)]));

        return state;
    }

    private sealed class Voter(params int[] votes) : IPlayerController
    {
        private bool _sawPerspective;
        public bool SawPerspectiveBeforeVote { get; private set; }
        public List<SelectionRequest> Ballots { get; } = [];
        public int TextRequests { get; private set; }
        public Task<IReadOnlyList<int>>? PendingVote { get; init; }

        public Task<IReadOnlyList<int>> SelectIndexesAsync(SelectionRequest request)
        {
            if (request.Prompt.StartsWith("Choose"))
                return Task.FromResult<IReadOnlyList<int>>([.. Enumerable.Range(0, request.SelectionCount)]);

            SawPerspectiveBeforeVote = _sawPerspective;
            Ballots.Add(request);
            return PendingVote ?? Task.FromResult<IReadOnlyList<int>>([votes[Ballots.Count - 1]]);
        }

        public Task<string> EnterTextAsync(TextRequest request)
        {
            TextRequests++;
            return Task.FromResult("a pirate");
        }

        public Task NotifyAsync(GameNotification notification)
        {
            if (notification.Message.Contains("a pirate"))
                _sawPerspective = true;

            return Task.CompletedTask;
        }

        public Task SetStatusAsync(string message) => Task.CompletedTask;
        public Task ShowGameInfoAsync(GameInfo info) => Task.CompletedTask;
        public Task ShowGameResultAsync(GameResult result) => Task.CompletedTask;
    }
}
