using System.Data;

using Microsoft.EntityFrameworkCore;

using NewsSnap.Application.Retention;
using NewsSnap.Infrastructure.Persistence;

namespace NewsSnap.Infrastructure.Retention;

public sealed class EfRetentionService(NewsSnapDbContext db) : IRetentionService
{
    public async Task<RunRetentionResult> RunAsync(
        RunRetentionRequest request,
        CancellationToken cancellationToken = default)
    {
        request.Validate();
        var cutoff = DateTimeOffset.UtcNow.AddDays(-request.RetentionDays);
        var cleared = 0;
        var batches = 0;

        while (true)
        {
            await using var tx = await db.Database.BeginTransactionAsync(
                IsolationLevel.ReadCommitted, cancellationToken);

            var batch = await db.Articles
                .Where(a => a.PublishedAt < cutoff && a.Extract != "")
                .OrderBy(a => a.PublishedAt)
                .Take(request.BatchSize)
                .ToListAsync(cancellationToken);

            if (batch.Count == 0)
            {
                await tx.RollbackAsync(cancellationToken);
                break;
            }

            foreach (var article in batch)
                article.ClearExtract();

            await db.SaveChangesAsync(cancellationToken);
            await tx.CommitAsync(cancellationToken);

            cleared += batch.Count;
            batches++;
            db.ChangeTracker.Clear();
        }

        return new RunRetentionResult(cleared, batches, cutoff);
    }
}