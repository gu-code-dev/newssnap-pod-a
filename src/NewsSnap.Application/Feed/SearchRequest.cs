namespace NewsSnap.Application.Feed;

public sealed record SearchRequest
{
    /// <summary>Text to search for.</summary>
    /// <example>election</example>
    public string? Q { get; init; }

    /// <summary>Language code of the stories.</summary>
    /// <example>en</example>
    public string? Lang { get; init; }

    /// <summary>Maximum number of results.</summary>
    /// <example>20</example>
    public int Limit { get; init; } = FeedLimits.DefaultPageSize;
}