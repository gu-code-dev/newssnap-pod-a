using System.Text.RegularExpressions;
using AngleSharp.Html.Parser;

namespace NewsSnap.PipelineWorker;

public static partial class HtmlCleaner
{
    public static string ToExtract(string? html, int maxLength = 300)
    {
        if (string.IsNullOrWhiteSpace(html)) return string.Empty;

        var doc = new HtmlParser().ParseDocument(html);
        foreach (var el in doc.QuerySelectorAll("script, style, noscript, iframe"))
            el.Remove();

        var text = WhitespaceRegex().Replace(doc.Body?.TextContent ?? string.Empty, " ").Trim();
        return text.Length <= maxLength ? text : text[..maxLength].TrimEnd();
    }

    [GeneratedRegex(@"\s+")]
    private static partial Regex WhitespaceRegex();
}
