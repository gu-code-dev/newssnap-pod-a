namespace NewsSnap.Application.Feed;

// Read-only queries. Infrastructure implements this, so Application stays free of EF Core.
public interface IStoryReadStore
{
    Task<IReadOnlyList<StorySummaryDto>> GetFeedAsync(
        string? category, string? lang, FeedCursor? after, int take, CancellationToken ct);

    Task<IReadOnlyList<StorySummaryDto>> SearchAsync(
        string terms, string? lang, int take, CancellationToken ct);

    Task<StoryDetailDto?> GetByIdAsync(Guid id, CancellationToken ct);
}