namespace RockPaperScissors.Models;

/// <summary>
/// Tracks cumulative Rock Paper Scissors session statistics.
/// </summary>
public sealed class GameStats
{
    public int Wins { get; private set; }
    public int Losses { get; private set; }
    public int Draws { get; private set; }
    public int CurrentWinStreak { get; private set; }
    public int BestWinStreak { get; private set; }

    public int TotalGames => Wins + Losses + Draws;

    public double WinRate => TotalGames == 0 ? 0.0 : (double)Wins / TotalGames;

    public void Record(RoundOutcome outcome)
    {
        switch (outcome)
        {
            case RoundOutcome.Win:
                Wins++;
                CurrentWinStreak++;
                if (CurrentWinStreak > BestWinStreak)
                {
                    BestWinStreak = CurrentWinStreak;
                }
                break;
            case RoundOutcome.Loss:
                Losses++;
                CurrentWinStreak = 0;
                break;
            case RoundOutcome.Draw:
                Draws++;
                CurrentWinStreak = 0;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(outcome), outcome, "Unknown round outcome.");
        }
    }

    public void Reset()
    {
        Wins = 0;
        Losses = 0;
        Draws = 0;
        CurrentWinStreak = 0;
        BestWinStreak = 0;
    }
}
