using Microsoft.EntityFrameworkCore;

using NewsSnap.Application.Interactions;
using NewsSnap.Domain.Entities;
using NewsSnap.Domain.Enums;

namespace NewsSnap.Infrastructure.Persistence;

public sealed class InteractionStore(NewsSnapDbContext db) : IInteractionStore
{
    public Task<bool> StoryExistsAsync(Guid storyId, CancellationToken ct) =>
        db.Stories.AnyAsync(s => s.Id == storyId, ct);

    public Task<bool> ReaderExistsAsync(Guid readerId, CancellationToken ct) =>
        db.Readers.AnyAsync(r => r.Id == readerId, ct);

    public async Task AddInteractionAsync(
        Guid readerId, Guid storyId, InteractionType type, CancellationToken ct)
    {
        var exists = await db.Interactions.AnyAsync(
            i => i.ReaderId == readerId && i.StoryId == storyId && i.Type == type, ct);
        if (exists)
        {
            return;
        }

        var reader = await db.Readers.FindAsync([readerId], ct);
        var story = await db.Stories.FindAsync([storyId], ct);
        db.Interactions.Add(Interaction.Create(reader!, story!, type));

        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            db.ChangeTracker.Clear();

            var addedByOtherRequest = await db.Interactions.AnyAsync(
                i => i.ReaderId == readerId && i.StoryId == storyId && i.Type == type, ct);
            if (!addedByOtherRequest)
            {
                throw;
            }
        }
    }

    public async Task RemoveInteractionAsync(
        Guid readerId, Guid storyId, InteractionType type, CancellationToken ct)
    {
        await db.Interactions
            .Where(i => i.ReaderId == readerId && i.StoryId == storyId && i.Type == type)
            .ExecuteDeleteAsync(ct);
    }

    public async Task AddCommentAsync(Comment comment, CancellationToken ct)
    {
        db.Comments.Add(comment);
        await db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<Comment>> ListCommentsAsync(
        Guid storyId,
        DateTimeOffset? afterCreatedAt,
        Guid? afterId,
        int take,
        CancellationToken ct)
    {
        var query = db.Comments.AsNoTracking()
            .Where(c => c.StoryId == storyId && c.RemovedAt == null);

        if (afterCreatedAt is not null && afterId is not null)
        {
            query = query.Where(c =>
                c.CreatedAt > afterCreatedAt ||
                (c.CreatedAt == afterCreatedAt && c.Id.CompareTo(afterId.Value) > 0));
        }

        return await query
            .OrderBy(c => c.CreatedAt)
            .ThenBy(c => c.Id)
            .Take(take)
            .ToListAsync(ct);
    }

    public Task<Comment?> FindCommentAsync(Guid commentId, CancellationToken ct) =>
        db.Comments.FirstOrDefaultAsync(c => c.Id == commentId, ct);

    public Task SaveChangesAsync(CancellationToken ct) =>
        db.SaveChangesAsync(ct);
}
