namespace RockPaperScissors.Models;

/// <summary>
/// Immutable summary of a completed round.
/// </summary>
public sealed record RoundResult(
    int RoundNumber,
    Choice PlayerChoice,
    Choice ComputerChoice,
    RoundOutcome Outcome,
    string Summary);
