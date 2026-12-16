# Rock Paper Scissors

A modern cross-platform C# (.NET 10) and Avalonia UI Rock Paper Scissors desktop game.

## Features

- Cross-platform desktop GUI built with **Avalonia UI** (runs on Linux, Windows, and macOS)
- Complete Rock Paper Scissors rules (Win, Loss, and Draw detection with descriptive matchup messages)
- Live scoreboard tracking Wins, Draws, Losses, Win Rate, Current Streak, and Best Streak
- Keyboard shortcuts in game: `1` / `R` (Rock), `2` / `P` (Paper), `3` / `S` (Scissors), `Esc` (Main Menu)
- Unit tests with xUnit covering game rules, statistics, and view-model state

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/)

## Run

```bash
dotnet run --project RockPaperScissors
```

## Test

```bash
dotnet test
```
