using PartyCards.Models;
using PartyCards.PlayerInteractions;
namespace PartyCards.Rules.Standard;


public static class StandardRoundActions
{
    public static async Task NotifyJudgeOfRoleAndCardsAsync(GameState state)
    {
        var controller = state.Judge.Controller;
        var reveal = new GameNotification("You are the judge.", [.. state.ActiveCards]);

        await controller.NotifyAsync(reveal);
        await controller.SetStatusAsync("Waiting for players to submit...");
    }

    public static async Task<CardSubmission> SelectCardAsync(Player player, GameState state)
    {
        var request = new SelectionRequest(
            state.ActiveCards.Count == 2
                ? "Choose one red card that matches both green cards"
                : "Choose a card to play",
            player.Hand,
            state.ActiveCards);

        var indexes = await player.Controller.SelectIndexesAsync(request);
        var index = indexes.Single();

        await player.Controller.SetStatusAsync("Waiting for other players to submit...");

        return new CardSubmission(player, [player.Hand[index]]);
    }
    
    public static Task<CardSubmission> GetWinningSubmissionAsync(GameState state)
    {
        var cards = state.Submissions
            .Select(submission => submission.Cards.Single())
            .ToArray();

        var request = new SelectionRequest(
            state.ActiveCards.Count == 2
                ? "Choose the red card that best matches both green cards"
                : "Choose the winning card",
            cards,
            state.ActiveCards);

        return AskJudgeAsync(state, request);
    }
    
    public static Task<CardSubmission> GetWinnerByVoteAsync(GameState state)
    {
        var answers = state.Submissions.ToDictionary(
            submission => submission,
            submission => submission.Cards.Single());

        return PlayerVoting.SelectWinnerAsync(state, answers);
    }

    public static async Task<CardSubmission> AskJudgeAsync(
        GameState state, SelectionRequest request)
    {
        var notification = new GameNotification(
            "The following submissions were played:",
            request.CardOptions);

        var tasks = state.Players
            .Where(player => player != state.Judge)
            .Select(async player =>
            {
                await player.Controller.NotifyAsync(notification);
                await player.Controller.SetStatusAsync(
                    "Waiting for the judge to select a winner...");
            });

        await Task.WhenAll(tasks);

        var indexes = await state.Judge.Controller.SelectIndexesAsync(request);

        return state.Submissions[indexes.Single()];
    }

    public static Task AnnounceWinnerAsync(GameState state, CardSubmission winner)
    {
        var notification = new GameNotification(
            $"Round {state.RoundNumber + 1} - {winner.Player.Name} won with:", winner.Cards);

        return Task.WhenAll(state.Players.Select(player =>
            player.Controller.NotifyAsync(notification)));
    }
}
