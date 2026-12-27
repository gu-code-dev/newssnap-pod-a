using NewsSnap.Domain.Entities;
using NewsSnap.Domain.Enums;

namespace NewsSnap.Application.Interactions;

public enum InteractionOutcome
{
    Done,
    StoryNotFound,
    ReaderNotFound,
    CommentNotFound,
    InvalidCursor,
}

public interface IInteractionService
{
    Task<InteractionOutcome> SetLikeAsync(
        Guid readerId, Guid storyId, bool liked, CancellationToken ct);

    Task<InteractionOutcome> SetBookmarkAsync(
        Guid readerId, Guid storyId, bool bookmarked, CancellationToken ct);

    Task<(InteractionOutcome Outcome, CommentDto? Comment)> AddCommentAsync(
        Guid readerId, Guid storyId, CreateCommentRequest request, CancellationToken ct);

    Task<(InteractionOutcome Outcome, CommentPageDto? Page)> ListCommentsAsync(
        Guid storyId, string? cursor, int limit, CancellationToken ct);

    Task<InteractionOutcome> RemoveCommentAsync(Guid commentId, CancellationToken ct);
}

public sealed class InteractionService(IInteractionStore store) : IInteractionService
{
    public const int MaxPageSize = 50;

    public Task<InteractionOutcome> SetLikeAsync(
        Guid readerId, Guid storyId, bool liked, CancellationToken ct) =>
        SetInteractionAsync(readerId, storyId, InteractionType.Like, liked, ct);

    public Task<InteractionOutcome> SetBookmarkAsync(
        Guid readerId, Guid storyId, bool bookmarked, CancellationToken ct) =>
        SetInteractionAsync(readerId, storyId, InteractionType.Save, bookmarked, ct);

    public async Task<(InteractionOutcome, CommentDto?)> AddCommentAsync(
        Guid readerId, Guid storyId, CreateCommentRequest request, CancellationToken ct)
    {
        var check = await CheckReaderAndStoryAsync(readerId, storyId, ct);
        if (check != InteractionOutcome.Done)
        {
            return (check, null);
        }

        var comment = Comment.Create(storyId, readerId, request.Text!);
        await store.AddCommentAsync(comment, ct);
        return (InteractionOutcome.Done, ToDto(comment));
    }

    public async Task<(InteractionOutcome, CommentPageDto?)> ListCommentsAsync(
        Guid storyId, string? cursor, int limit, CancellationToken ct)
    {
        if (!await store.StoryExistsAsync(storyId, ct))
        {
            return (InteractionOutcome.StoryNotFound, null);
        }

        if (!CommentCursor.TryDecode(cursor, out var afterCreatedAt, out var afterId))
        {
            return (InteractionOutcome.InvalidCursor, null);
        }

        var take = Math.Clamp(limit, 1, MaxPageSize);
        var rows = await store.ListCommentsAsync(
            storyId,
            string.IsNullOrWhiteSpace(cursor) ? null : afterCreatedAt,
            string.IsNullOrWhiteSpace(cursor) ? null : afterId,
            take + 1,
            ct);

        var items = rows.Take(take).Select(ToDto).ToList();
        var next = rows.Count > take
            ? CommentCursor.Encode(items[^1].CreatedAt, items[^1].Id)
            : null;

        return (InteractionOutcome.Done, new CommentPageDto(items, next));
    }

    public async Task<InteractionOutcome> RemoveCommentAsync(
        Guid commentId, CancellationToken ct)
    {
        var comment = await store.FindCommentAsync(commentId, ct);
        if (comment is null)
        {
            return InteractionOutcome.CommentNotFound;
        }

        comment.Remove();
        await store.SaveChangesAsync(ct);
        return InteractionOutcome.Done;
    }

    private async Task<InteractionOutcome> SetInteractionAsync(
        Guid readerId, Guid storyId, InteractionType type, bool on, CancellationToken ct)
    {
        var check = await CheckReaderAndStoryAsync(readerId, storyId, ct);
        if (check != InteractionOutcome.Done)
        {
            return check;
        }

        if (on)
        {
            await store.AddInteractionAsync(readerId, storyId, type, ct);
        }
        else
        {
            await store.RemoveInteractionAsync(readerId, storyId, type, ct);
        }

        return InteractionOutcome.Done;
    }

    private async Task<InteractionOutcome> CheckReaderAndStoryAsync(
        Guid readerId, Guid storyId, CancellationToken ct)
    {
        if (!await store.ReaderExistsAsync(readerId, ct))
        {
            return InteractionOutcome.ReaderNotFound;
        }

        if (!await store.StoryExistsAsync(storyId, ct))
        {
            return InteractionOutcome.StoryNotFound;
        }

        return InteractionOutcome.Done;
    }

    private static CommentDto ToDto(Comment c) =>
        new(c.Id, c.StoryId, c.ReaderId, c.Text, c.CreatedAt);
}
