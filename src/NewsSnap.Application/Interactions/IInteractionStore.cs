using NewsSnap.Domain.Entities;
using NewsSnap.Domain.Enums;

namespace NewsSnap.Application.Interactions;

public interface IInteractionStore
{
    Task<bool> StoryExistsAsync(Guid storyId, CancellationToken ct);

    Task<bool> ReaderExistsAsync(Guid readerId, CancellationToken ct);

    Task AddInteractionAsync(
        Guid readerId, Guid storyId, InteractionType type, CancellationToken ct);

    Task RemoveInteractionAsync(
        Guid readerId, Guid storyId, InteractionType type, CancellationToken ct);

    Task AddCommentAsync(Comment comment, CancellationToken ct);

    Task<IReadOnlyList<Comment>> ListCommentsAsync(
        Guid storyId,
        DateTimeOffset? afterCreatedAt,
        Guid? afterId,
        int take,
        CancellationToken ct);

    Task<Comment?> FindCommentAsync(Guid commentId, CancellationToken ct);

    Task SaveChangesAsync(CancellationToken ct);
}
