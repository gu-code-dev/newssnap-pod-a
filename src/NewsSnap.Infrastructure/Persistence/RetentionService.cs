using Microsoft.EntityFrameworkCore;

using NewsSnap.Application.Retention;

namespace NewsSnap.Infrastructure.Persistence;

public sealed class RetentionService(NewsSnapDbContext db) : IRetentionService
{
    private const int BatchSize = 1000;

    public async Task<int> ClearOldExtractsAsync(int retentionDays, CancellationToken ct = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(retentionDays);

        var cutoff = DateTimeOffset.UtcNow.AddDays(-retentionDays);
        var total = 0;
        int rows;

        do
        {
            await using var tx = await db.Database.BeginTransactionAsync(ct);

            rows = await db.Articles
                .Where(a => a.PublishedAt < cutoff && a.Extract != "")
                .Take(BatchSize)
                .ExecuteUpdateAsync(s => s.SetProperty(a => a.Extract, string.Empty), ct);

            await tx.CommitAsync(ct);
            total += rows;
        }
        while (rows > 0);

        return total;
    }
}