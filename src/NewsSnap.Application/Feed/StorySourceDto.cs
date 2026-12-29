namespace NewsSnap.Application.Feed;

public sealed record StorySourceDto(string Name, string Title, string Link, DateTimeOffset PublishedAt);