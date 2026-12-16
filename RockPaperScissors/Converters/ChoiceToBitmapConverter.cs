using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using RockPaperScissors.Models;

namespace RockPaperScissors.Converters;

/// <summary>
/// Converts a <see cref="Choice"/> value into its corresponding cached <see cref="Bitmap"/> asset.
/// </summary>
public sealed class ChoiceToBitmapConverter : IValueConverter
{
    private static readonly Dictionary<Choice, Bitmap> Cache = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not Choice choice)
        {
            return null;
        }

        if (Cache.TryGetValue(choice, out Bitmap? cached))
        {
            return cached;
        }

        string fileName = choice switch
        {
            Choice.Rock => "rock.png",
            Choice.Paper => "paper.png",
            Choice.Scissors => "scissors.png",
            _ => throw new ArgumentOutOfRangeException(nameof(value), choice, "Unknown choice.")
        };

        var uri = new Uri($"avares://RockPaperScissors/Assets/{fileName}");
        using Stream stream = AssetLoader.Open(uri);
        var bitmap = new Bitmap(stream);
        Cache[choice] = bitmap;
        return bitmap;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
