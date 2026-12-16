using RockPaperScissors.Models;
using RockPaperScissors.Services;
using Xunit;

namespace RockPaperScissors.Tests;

public sealed class RockPaperScissorsGameTests
{
    [Theory]
    [InlineData(Choice.Rock, Choice.Scissors, RoundOutcome.Win)]
    [InlineData(Choice.Paper, Choice.Rock, RoundOutcome.Win)]
    [InlineData(Choice.Scissors, Choice.Paper, RoundOutcome.Win)]
    [InlineData(Choice.Rock, Choice.Paper, RoundOutcome.Loss)]
    [InlineData(Choice.Paper, Choice.Scissors, RoundOutcome.Loss)]
    [InlineData(Choice.Scissors, Choice.Rock, RoundOutcome.Loss)]
    [InlineData(Choice.Rock, Choice.Rock, RoundOutcome.Draw)]
    [InlineData(Choice.Paper, Choice.Paper, RoundOutcome.Draw)]
    [InlineData(Choice.Scissors, Choice.Scissors, RoundOutcome.Draw)]
    public void Evaluate_ReturnsExpectedOutcomeForAllMatchups(
        Choice playerChoice,
        Choice computerChoice,
        RoundOutcome expectedOutcome)
    {
        RoundOutcome actual = RockPaperScissorsGame.Evaluate(playerChoice, computerChoice);

        Assert.Equal(expectedOutcome, actual);
    }

    [Fact]
    public void PlayRound_UpdatesStatsHistoryAndLastResult()
    {
        var computerMoves = new Queue<Choice>([Choice.Scissors, Choice.Rock, Choice.Paper]);
        var game = new RockPaperScissorsGame(() => computerMoves.Dequeue());

        RoundResult r1 = game.PlayRound(Choice.Rock);
        RoundResult r2 = game.PlayRound(Choice.Rock);
        RoundResult r3 = game.PlayRound(Choice.Rock);

        Assert.Equal(RoundOutcome.Win, r1.Outcome);
        Assert.Equal("You win! Rock crushes Scissors.", r1.Summary);

        Assert.Equal(RoundOutcome.Draw, r2.Outcome);
        Assert.Equal("Draw! Both chose Rock.", r2.Summary);

        Assert.Equal(RoundOutcome.Loss, r3.Outcome);
        Assert.Equal("You lose! Paper covers Rock.", r3.Summary);

        Assert.Equal(3, game.History.Count);
        Assert.Equal(r3, game.LastResult);
        Assert.Equal(1, game.Stats.Wins);
        Assert.Equal(1, game.Stats.Draws);
        Assert.Equal(1, game.Stats.Losses);
        Assert.Equal(3, game.Stats.TotalGames);
    }

    [Fact]
    public void Reset_ClearsStatsHistoryAndLastResult()
    {
        var game = new RockPaperScissorsGame(() => Choice.Scissors);
        game.PlayRound(Choice.Rock);

        game.Reset();

        Assert.Null(game.LastResult);
        Assert.Empty(game.History);
        Assert.Equal(0, game.Stats.TotalGames);
        Assert.Equal(0, game.Stats.Wins);
    }
}
