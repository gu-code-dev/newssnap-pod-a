namespace NewsSnap.Domain.Events;

public sealed record StoryReady(
    Guid StoryId,
    DateTimeOffset OccurredAt);