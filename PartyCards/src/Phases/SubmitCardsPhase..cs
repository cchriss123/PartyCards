using PartyCards.Models;
using SelectionRequest = PartyCards.Interactions.SelectionRequest;

namespace PartyCards.Phases;

public sealed class SubmitCardsPhase(
    Func<Player, GameState, bool> canSubmit) : IGamePhase
{
    public async Task ExecuteAsync(GameState state)
    {
        state.Submissions.Clear();

        var tasks = state.Players
            .Where(player => canSubmit(player, state))
            .Select(player => SelectCardAsync(player, state));

        var submissions = await Task.WhenAll(tasks);

        foreach (var submission in submissions)
        {
            submission.Player.RemoveCardFromHand(submission.Card);
            state.Submissions.Add(submission);
        }
    }

    private static async Task<CardSubmission> SelectCardAsync(
        Player player, GameState state)
    {
        var request = new SelectionRequest(
            "Choose a card to play",
            player.Hand,
            state.ActiveCards
            );

        var index = await player.Interaction.SelectIndexAsync(request);

        return new CardSubmission(player, player.Hand[index]);
    }
}