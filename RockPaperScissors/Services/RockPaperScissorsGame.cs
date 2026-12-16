using RockPaperScissors.Models;

namespace RockPaperScissors.Services;

/// <summary>
/// Encapsulates Rock Paper Scissors rules, round execution, and statistics tracking.
/// </summary>
public sealed class RockPaperScissorsGame
{
    private readonly Func<Choice> _computerChoiceProvider;
    private readonly List<RoundResult> _history = [];

    public RockPaperScissorsGame(Func<Choice>? computerChoiceProvider = null)
    {
        _computerChoiceProvider = computerChoiceProvider ?? CreateRandomChoice;
    }

    public GameStats Stats { get; } = new();

    public RoundResult? LastResult { get; private set; }

    public IReadOnlyList<RoundResult> History => _history;

    public RoundResult PlayRound(Choice playerChoice)
    {
        if (!Enum.IsDefined(playerChoice))
        {
            throw new ArgumentOutOfRangeException(nameof(playerChoice), playerChoice, "Invalid move choice.");
        }

        Choice computerChoice = _computerChoiceProvider();
        RoundOutcome outcome = Evaluate(playerChoice, computerChoice);
        Stats.Record(outcome);

        string summary = DescribeMatchup(playerChoice, computerChoice, outcome);
        var result = new RoundResult(
            RoundNumber: Stats.TotalGames,
            PlayerChoice: playerChoice,
            ComputerChoice: computerChoice,
            Outcome: outcome,
            Summary: summary);

        LastResult = result;
        _history.Add(result);
        return result;
    }

    public void Reset()
    {
        Stats.Reset();
        LastResult = null;
        _history.Clear();
    }

    public static RoundOutcome Evaluate(Choice playerChoice, Choice computerChoice)
    {
        if (playerChoice == computerChoice)
        {
            return RoundOutcome.Draw;
        }

        return (playerChoice, computerChoice) switch
        {
            (Choice.Rock, Choice.Scissors) => RoundOutcome.Win,
            (Choice.Paper, Choice.Rock) => RoundOutcome.Win,
            (Choice.Scissors, Choice.Paper) => RoundOutcome.Win,
            _ => RoundOutcome.Loss
        };
    }

    public static string DescribeMatchup(Choice playerChoice, Choice computerChoice, RoundOutcome outcome)
    {
        if (outcome == RoundOutcome.Draw)
        {
            return $"Draw! Both chose {playerChoice}.";
        }

        (Choice winner, Choice loser) = outcome == RoundOutcome.Win
            ? (playerChoice, computerChoice)
            : (computerChoice, playerChoice);

        string verb = (winner, loser) switch
        {
            (Choice.Rock, Choice.Scissors) => "crushes",
            (Choice.Paper, Choice.Rock) => "covers",
            (Choice.Scissors, Choice.Paper) => "cuts",
            _ => "beats"
        };

        string prefix = outcome == RoundOutcome.Win ? "You win!" : "You lose!";
        return $"{prefix} {winner} {verb} {loser}.";
    }

    private static Choice CreateRandomChoice() => (Choice)Random.Shared.Next(3);
}
