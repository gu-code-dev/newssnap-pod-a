namespace NewsSnap.Application.Feed;

public sealed record FeedPageDto(IReadOnlyList<StorySummaryDto> Items, string? NextCursor);