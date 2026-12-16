using Avalonia.Controls;
using Avalonia.Input;
using RockPaperScissors.Models;
using RockPaperScissors.ViewModels;

namespace RockPaperScissors.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContextChanged += OnDataContextChanged;
        KeyDown += OnWindowKeyDown;
    }

    private void OnDataContextChanged(object? sender, EventArgs e)
    {
        if (DataContext is MainWindowViewModel viewModel)
        {
            viewModel.ExitRequested -= OnExitRequested;
            viewModel.ExitRequested += OnExitRequested;
        }
    }

    private void OnExitRequested(object? sender, EventArgs e) => Close();

    private void OnWindowKeyDown(object? sender, KeyEventArgs e)
    {
        if (DataContext is not MainWindowViewModel viewModel || !viewModel.IsInGame)
        {
            return;
        }

        Choice? choice = e.Key switch
        {
            Key.D1 or Key.NumPad1 or Key.R => Choice.Rock,
            Key.D2 or Key.NumPad2 or Key.P => Choice.Paper,
            Key.D3 or Key.NumPad3 or Key.S => Choice.Scissors,
            _ => null
        };

        if (choice is not null)
        {
            viewModel.PlayChoiceCommand.Execute(choice.Value);
            e.Handled = true;
        }
        else if (e.Key == Key.Escape)
        {
            viewModel.ReturnToMenuCommand.Execute(null);
            e.Handled = true;
        }
    }
}
