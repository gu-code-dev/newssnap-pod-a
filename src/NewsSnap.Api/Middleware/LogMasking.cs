using System.Text.RegularExpressions;

namespace NewsSnap.Api.Middleware;

public static partial class LogMasking
{
    public static string MaskEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return string.Empty;
        }

        var at = email.IndexOf('@');
        if (at <= 0)
        {
            return "***";
        }

        var name = email[..at];
        var shown = name.Length <= 2 ? name[..1] : name[..2];
        return $"{shown}***{email[at..]}";
    }

    public static string MaskText(string? text) =>
        string.IsNullOrEmpty(text)
            ? string.Empty
            : EmailPattern().Replace(text, match => MaskEmail(match.Value));

    [GeneratedRegex(@"[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}")]
    private static partial Regex EmailPattern();
}