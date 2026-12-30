namespace NewsSnap.Application.Feed;

public sealed record FeedPageV2Dto(IReadOnlyList<StorySummaryV2Dto> Items, string? NextCursor)
{
    public static FeedPageV2Dto From(FeedPageDto page) =>
        new(page.Items.Select(StorySummaryV2Dto.From).ToList(), page.NextCursor);
}

// Score and Signals stay empty until personal ranking arrives in M5.
public sealed record StorySummaryV2Dto(
    Guid Id,
    string Headline,
    string? Category,
    string? Snap,
    int SourceCount,
    DateTimeOffset ReadyAt,
    double? Score,
    IReadOnlyList<string> Signals)
{
    public static StorySummaryV2Dto From(StorySummaryDto s) =>
        new(s.Id, s.Headline, s.Category, s.Snap, s.SourceCount, s.ReadyAt, null, []);
}