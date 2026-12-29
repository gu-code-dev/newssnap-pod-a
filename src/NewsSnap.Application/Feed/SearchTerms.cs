using System.Text.RegularExpressions;

namespace NewsSnap.Application.Feed;

public static partial class SearchTerms
{
    // Full-text search ignores these words, and an AND with one of them can match nothing.
    private static readonly HashSet<string> s_stopWords = new(StringComparer.OrdinalIgnoreCase)
    {
        "a", "an", "and", "are", "as", "at", "be", "by", "for", "from", "in", "is",
        "it", "of", "on", "or", "that", "the", "to", "was", "with"
    };

    // Turns reader text into a safe CONTAINSTABLE condition, or null if no word is left.
    public static string? Build(string? text)
    {
        var words = Word().Matches(text ?? string.Empty)
            .Select(m => m.Value)
            .Where(w => !s_stopWords.Contains(w))
            .Select(w => $"\"{w}\"")
            .ToList();

        return words.Count == 0 ? null : string.Join(" AND ", words);
    }

    // \p{M} keeps Hindi and Tamil vowel signs inside their word.
    [GeneratedRegex(@"[\p{L}\p{M}\p{N}]+")]
    private static partial Regex Word();
}