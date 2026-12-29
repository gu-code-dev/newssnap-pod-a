namespace NewsSnap.Application.Feed;

public sealed record SearchRequest
{
    public string? Q { get; init; }

    public string? Lang { get; init; }

    public int Limit { get; init; } = FeedLimits.DefaultPageSize;
}