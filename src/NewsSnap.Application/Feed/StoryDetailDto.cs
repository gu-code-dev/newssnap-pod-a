namespace NewsSnap.Application.Feed;

public sealed record StoryDetailDto(
    Guid Id,
    string Headline,
    string? Category,
    IReadOnlyList<StorySourceDto> Sources,
    IReadOnlyList<SnapDto> Snaps);