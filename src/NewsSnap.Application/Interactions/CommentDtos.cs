namespace NewsSnap.Application.Interactions;

public sealed record CreateCommentRequest(string? Text);

public sealed record CommentDto(
    Guid Id,
    Guid StoryId,
    Guid ReaderId,
    string Text,
    DateTimeOffset CreatedAt);

public sealed record CommentPageDto(
    IReadOnlyList<CommentDto> Items,
    string? NextCursor);
