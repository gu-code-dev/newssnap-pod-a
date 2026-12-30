namespace NewsSnap.Application.Feed;

public sealed record FeedRequest
{
    /// <summary>Category to filter by.</summary>
    /// <example>Sports</example>
    public string? Category { get; init; }

    /// <summary>Language code of the stories.</summary>
    /// <example>en</example>
    public string? Lang { get; init; }

    /// <summary>Cursor returned by the previous page.</summary>
    /// <example></example>
    public string? Cursor { get; init; }

    /// <summary>Number of stories per page.</summary>
    /// <example>20</example>
    public int PageSize { get; init; } = FeedLimits.DefaultPageSize;
}