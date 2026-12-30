using Serilog.Core;
using Serilog.Events;

namespace NewsSnap.Api.Middleware;

public sealed class MaskingEnricher : ILogEventEnricher
{
    private static readonly string[] SensitiveNames =
        ["Email", "AuthorEmail", "CommentAuthor", "AuthorName", "DisplayName"];

    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        foreach (var name in SensitiveNames)
        {
            if (logEvent.Properties.TryGetValue(name, out var value)
                && value is ScalarValue { Value: string text })
            {
                logEvent.AddOrUpdateProperty(
                    propertyFactory.CreateProperty(name, LogMasking.MaskText(text)));
            }
        }
    }
}