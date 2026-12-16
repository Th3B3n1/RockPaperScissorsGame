using System.Windows.Input;
using RockPaperScissors.Models;
using RockPaperScissors.Services;

namespace RockPaperScissors.ViewModels;

/// <summary>
/// Coordinates the main menu and active Rock Paper Scissors gameplay state.
/// </summary>
public sealed class MainWindowViewModel : ViewModelBase
{
    private readonly RockPaperScissorsGame _game;
    private bool _isInGame;
    private Choice? _playerChoice;
    private Choice? _computerChoice;
    private RoundOutcome? _lastOutcome;
    private string _statusMessage = "Choose Rock, Paper, or Scissors to start!";

    public MainWindowViewModel(RockPaperScissorsGame? game = null)
    {
        _game = game ?? new RockPaperScissorsGame();

        StartNewGameCommand = new RelayCommand(StartNewGame);
        ReturnToMenuCommand = new RelayCommand(ReturnToMenu);
        ResetStatsCommand = new RelayCommand(ResetStats);
        ExitCommand = new RelayCommand(() => ExitRequested?.Invoke(this, EventArgs.Empty));
        PlayChoiceCommand = new RelayCommand<Choice>(PlayChoice);
    }

    public event EventHandler? ExitRequested;

    public ICommand StartNewGameCommand { get; }
    public ICommand ReturnToMenuCommand { get; }
    public ICommand ResetStatsCommand { get; }
    public ICommand ExitCommand { get; }
    public ICommand PlayChoiceCommand { get; }

    public bool IsMenuVisible => !IsInGame;

    public bool IsInGame
    {
        get => _isInGame;
        private set
        {
            if (SetField(ref _isInGame, value))
            {
                OnPropertyChanged(nameof(IsMenuVisible));
            }
        }
    }

    public Choice? PlayerChoice
    {
        get => _playerChoice;
        private set
        {
            if (SetField(ref _playerChoice, value))
            {
                OnPropertyChanged(nameof(PlayerChoiceLabel));
            }
        }
    }

    public Choice? ComputerChoice
    {
        get => _computerChoice;
        private set
        {
            if (SetField(ref _computerChoice, value))
            {
                OnPropertyChanged(nameof(ComputerChoiceLabel));
            }
        }
    }

    public RoundOutcome? LastOutcome
    {
        get => _lastOutcome;
        private set
        {
            if (SetField(ref _lastOutcome, value))
            {
                OnPropertyChanged(nameof(IsWinOutcome));
                OnPropertyChanged(nameof(IsLossOutcome));
                OnPropertyChanged(nameof(IsDrawOutcome));
            }
        }
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetField(ref _statusMessage, value);
    }

    public string PlayerChoiceLabel => PlayerChoice?.ToString() ?? "Waiting...";
    public string ComputerChoiceLabel => ComputerChoice?.ToString() ?? "Waiting...";

    public bool IsWinOutcome => LastOutcome == RoundOutcome.Win;
    public bool IsLossOutcome => LastOutcome == RoundOutcome.Loss;
    public bool IsDrawOutcome => LastOutcome == RoundOutcome.Draw;

    public int Wins => _game.Stats.Wins;
    public int Losses => _game.Stats.Losses;
    public int Draws => _game.Stats.Draws;
    public int TotalGames => _game.Stats.TotalGames;
    public int CurrentWinStreak => _game.Stats.CurrentWinStreak;
    public int BestWinStreak => _game.Stats.BestWinStreak;
    public string WinRateText => $"{_game.Stats.WinRate * 100:0.#}%";
    public string RoundLabel => TotalGames == 0 ? "Ready" : $"Round {TotalGames}";

    private void StartNewGame()
    {
        IsInGame = true;
    }

    private void ReturnToMenu()
    {
        IsInGame = false;
    }

    private void PlayChoice(Choice choice)
    {
        RoundResult result = _game.PlayRound(choice);
        PlayerChoice = result.PlayerChoice;
        ComputerChoice = result.ComputerChoice;
        LastOutcome = result.Outcome;
        StatusMessage = result.Summary;
        NotifyStatsChanged();
    }

    private void ResetStats()
    {
        _game.Reset();
        PlayerChoice = null;
        ComputerChoice = null;
        LastOutcome = null;
        StatusMessage = "Score reset. Choose Rock, Paper, or Scissors!";
        NotifyStatsChanged();
    }

    private void NotifyStatsChanged()
    {
        OnPropertyChanged(nameof(Wins));
        OnPropertyChanged(nameof(Losses));
        OnPropertyChanged(nameof(Draws));
        OnPropertyChanged(nameof(TotalGames));
        OnPropertyChanged(nameof(CurrentWinStreak));
        OnPropertyChanged(nameof(BestWinStreak));
        OnPropertyChanged(nameof(WinRateText));
        OnPropertyChanged(nameof(RoundLabel));
    }
}
