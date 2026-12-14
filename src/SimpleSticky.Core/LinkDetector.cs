using System.Text.RegularExpressions;

namespace SimpleSticky.Core;

public sealed record DetectedLink(string Text, string Url, int Index, int Length)
{
    public string Display
    {
        get
        {
            if (Uri.TryCreate(Url, UriKind.Absolute, out var uri))
            {
                var path = uri.AbsolutePath == "/" ? string.Empty : uri.AbsolutePath;
                var display = uri.Host + path;
                return display.Length <= 42 ? display : display[..39] + "…";
            }
            return Text;
        }
    }
}

public static partial class LinkDetector
{
    [GeneratedRegex(@"(?i)\b(?:https?://|www\.)[^\s<>""']+")]
    private static partial Regex LinkRegex();

    public static IReadOnlyList<DetectedLink> FindAll(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return Array.Empty<DetectedLink>();

        var links = new List<DetectedLink>();
        foreach (Match match in LinkRegex().Matches(text))
        {
            var value = TrimTrailingPunctuation(match.Value);
            if (value.Length == 0)
                continue;

            var url = value.StartsWith("www.", StringComparison.OrdinalIgnoreCase)
                ? "https://" + value
                : value;

            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
                continue;

            links.Add(new DetectedLink(value, url, match.Index, value.Length));
        }
        return links;
    }

    public static IReadOnlyList<DetectedLink> FindDistinct(string? text) =>
        FindAll(text)
            .GroupBy(l => l.Url, StringComparer.OrdinalIgnoreCase)
            .Select(g => g.First())
            .ToList();

    public static DetectedLink? FindAt(string? text, int characterIndex) =>
        FindAll(text).FirstOrDefault(l =>
            characterIndex >= l.Index && characterIndex < l.Index + l.Length);

    private static string TrimTrailingPunctuation(string value)
    {
        while (value.Length > 0)
        {
            var last = value[^1];
            if (".,;:!?".Contains(last))
            {
                value = value[..^1];
                continue;
            }
            if (last == ')' && value.Count(c => c == '(') < value.Count(c => c == ')'))
            {
                value = value[..^1];
                continue;
            }
            if (last == ']' && value.Count(c => c == '[') < value.Count(c => c == ']'))
            {
                value = value[..^1];
                continue;
            }
            break;
        }
        return value;
    }
}
