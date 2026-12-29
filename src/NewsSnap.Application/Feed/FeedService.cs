namespace NewsSnap.Application.Feed;

public sealed class FeedService(IStoryReadStore store) : IFeedService
{
    public async Task<FeedPageDto> GetFeedAsync(FeedRequest request, CancellationToken ct)
    {
        FeedCursor.TryDecode(request.Cursor, out var after);

        // One extra row tells us whether another page exists.
        var rows = await store.GetFeedAsync(
            request.Category, request.Lang, after, request.PageSize + 1, ct);

        var items = rows.Take(request.PageSize).ToList();
        var next = rows.Count > request.PageSize
            ? new FeedCursor(items[^1].ReadyAt, items[^1].Id).Encode()
            : null;

        return new FeedPageDto(items, next);
    }

    public Task<IReadOnlyList<StorySummaryDto>> SearchAsync(SearchRequest request, CancellationToken ct)
    {
        var terms = SearchTerms.Build(request.Q)
            ?? throw new ArgumentException("No searchable word.", nameof(request));

        return store.SearchAsync(terms, request.Lang, request.Limit, ct);
    }

    public Task<StoryDetailDto?> GetByIdAsync(Guid id, CancellationToken ct) =>
        store.GetByIdAsync(id, ct);
}