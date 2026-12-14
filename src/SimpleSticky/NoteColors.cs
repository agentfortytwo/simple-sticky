using System.Windows.Media;

namespace SimpleSticky;

public sealed record NoteColor(string Key, string Background, string Header, string Text);

public static class NoteColors
{
    public static readonly IReadOnlyList<NoteColor> All = new[]
    {
        new NoteColor("Yellow",   "#FFF3A6", "#FFE873", "#33302A"),
        new NoteColor("Pink",     "#FFD9E8", "#FFB9D4", "#3A2A32"),
        new NoteColor("Mint",     "#CDEEDD", "#A8E2C4", "#24352C"),
        new NoteColor("Blue",     "#CFE6FF", "#A9D0FF", "#26313E"),
        new NoteColor("Lavender", "#E2DBFF", "#C6B9FF", "#302B40"),
        new NoteColor("Peach",    "#FFE0C2", "#FFC794", "#3A3026"),
        new NoteColor("Graphite", "#3A3A3C", "#2C2C2E", "#F2F2F7"),
    };

    public static NoteColor Get(string? key) =>
        All.FirstOrDefault(c => c.Key.Equals(key, StringComparison.OrdinalIgnoreCase))
        ?? All[0];

    public static SolidColorBrush Brush(string hex) =>
        new((Color)ColorConverter.ConvertFromString(hex));
}
