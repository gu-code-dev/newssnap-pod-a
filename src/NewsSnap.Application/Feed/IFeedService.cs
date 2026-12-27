namespace NewsSnap.Application.Feed;

public interface IFeedService
{
    Task<FeedPageDto> GetFeedAsync(FeedRequest request, CancellationToken ct);

    Task<IReadOnlyList<StorySummaryDto>> SearchAsync(SearchRequest request, CancellationToken ct);

    Task<StoryDetailDto?> GetByIdAsync(Guid id, CancellationToken ct);
}