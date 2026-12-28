using Microsoft.EntityFrameworkCore;

using NewsSnap.Application.Sources;
using NewsSnap.Domain.Entities;

namespace NewsSnap.Infrastructure.Persistence;

public sealed class SourceStore(NewsSnapDbContext db) : ISourceStore
{
    public Task<bool> ExistsAsync(string feedUrl, CancellationToken ct) =>
        db.Sources.AnyAsync(s => s.FeedUrl == feedUrl, ct);

    public async Task AddAsync(Source source, CancellationToken ct)
    {
        db.Sources.Add(source);
        await db.SaveChangesAsync(ct);
    }
    public Task<Source?> FindAsync(Guid id, CancellationToken ct) =>
    db.Sources.FirstOrDefaultAsync(s => s.Id == id, ct);

    public Task SaveAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
}