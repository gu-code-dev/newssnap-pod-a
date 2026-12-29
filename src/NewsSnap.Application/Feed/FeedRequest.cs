namespace NewsSnap.Application.Feed;

public sealed record FeedRequest
{
    public string? Category { get; init; }

    public string? Lang { get; init; }

    public string? Cursor { get; init; }

    public int PageSize { get; init; } = FeedLimits.DefaultPageSize;
}