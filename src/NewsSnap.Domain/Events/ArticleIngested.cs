namespace NewsSnap.Domain.Events;

public sealed record ArticleIngested(
    Guid ArticleId,
    Guid SourceId,
    DateTimeOffset OccurredAt);