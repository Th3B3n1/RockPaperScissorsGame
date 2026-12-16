using RockPaperScissors.Models;
using Xunit;

namespace RockPaperScissors.Tests;

public sealed class GameStatsTests
{
    [Fact]
    public void Record_TracksWinStreaksAndWinRate()
    {
        var stats = new GameStats();

        stats.Record(RoundOutcome.Win);
        stats.Record(RoundOutcome.Win);
        stats.Record(RoundOutcome.Draw);
        stats.Record(RoundOutcome.Win);
        stats.Record(RoundOutcome.Loss);

        Assert.Equal(3, stats.Wins);
        Assert.Equal(1, stats.Draws);
        Assert.Equal(1, stats.Losses);
        Assert.Equal(5, stats.TotalGames);
        Assert.Equal(0, stats.CurrentWinStreak);
        Assert.Equal(2, stats.BestWinStreak);
        Assert.Equal(0.6, stats.WinRate, precision: 6);
    }

    [Fact]
    public void WinRate_IsZeroWhenNoGamesPlayed()
    {
        var stats = new GameStats();

        Assert.Equal(0, stats.TotalGames);
        Assert.Equal(0.0, stats.WinRate);
    }
}
