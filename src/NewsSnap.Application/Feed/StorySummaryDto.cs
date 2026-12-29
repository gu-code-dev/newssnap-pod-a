namespace NewsSnap.Application.Feed;

public sealed record StorySummaryDto(
    Guid Id,
    string Headline,
    string? Category,
    string? Snap,
    int SourceCount,
    DateTimeOffset ReadyAt);