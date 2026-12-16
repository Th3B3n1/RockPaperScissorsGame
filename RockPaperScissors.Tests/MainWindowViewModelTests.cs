using RockPaperScissors.Models;
using RockPaperScissors.Services;
using RockPaperScissors.ViewModels;
using Xunit;

namespace RockPaperScissors.Tests;

public sealed class MainWindowViewModelTests
{
    [Fact]
    public void InitialState_ShowsMainMenuWithZeroStats()
    {
        var vm = new MainWindowViewModel(new RockPaperScissorsGame(() => Choice.Rock));

        Assert.True(vm.IsMenuVisible);
        Assert.False(vm.IsInGame);
        Assert.Null(vm.PlayerChoice);
        Assert.Null(vm.ComputerChoice);
        Assert.Equal("Ready", vm.RoundLabel);
        Assert.Equal("0%", vm.WinRateText);
    }

    [Fact]
    public void NavigationAndGameplayCommands_UpdateProperties()
    {
        var vm = new MainWindowViewModel(new RockPaperScissorsGame(() => Choice.Rock));

        vm.StartNewGameCommand.Execute(null);
        Assert.True(vm.IsInGame);
        Assert.False(vm.IsMenuVisible);

        vm.PlayChoiceCommand.Execute(Choice.Paper);
        Assert.Equal(Choice.Paper, vm.PlayerChoice);
        Assert.Equal(Choice.Rock, vm.ComputerChoice);
        Assert.True(vm.IsWinOutcome);
        Assert.Equal(1, vm.Wins);
        Assert.Equal("Round 1", vm.RoundLabel);
        Assert.Equal("100%", vm.WinRateText);

        vm.ResetStatsCommand.Execute(null);
        Assert.Null(vm.PlayerChoice);
        Assert.Null(vm.ComputerChoice);
        Assert.Equal(0, vm.TotalGames);
        Assert.Equal("Ready", vm.RoundLabel);

        vm.ReturnToMenuCommand.Execute(null);
        Assert.True(vm.IsMenuVisible);
        Assert.False(vm.IsInGame);
    }

    [Fact]
    public void ExitCommand_RaisesExitRequested()
    {
        var vm = new MainWindowViewModel();
        bool exitRaised = false;
        vm.ExitRequested += (_, _) => exitRaised = true;

        vm.ExitCommand.Execute(null);

        Assert.True(exitRaised);
    }
}
