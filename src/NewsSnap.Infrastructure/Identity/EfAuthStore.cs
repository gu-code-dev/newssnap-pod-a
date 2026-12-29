using Microsoft.EntityFrameworkCore;

using NewsSnap.Domain.Entities;
using NewsSnap.Infrastructure.Persistence;

namespace NewsSnap.Infrastructure.Identity;

public sealed class EfAuthStore(NewsSnapDbContext db) : IAuthStore
{
    public Task<UserAccount?> FindByEmailAsync(string email, CancellationToken ct) =>
        db.Users.AsNoTracking().SingleOrDefaultAsync(u => u.Email == email, ct);

    public Task<UserAccount?> FindByIdAsync(Guid id, CancellationToken ct) =>
        db.Users.AsNoTracking().SingleOrDefaultAsync(u => u.Id == id, ct);

    public async Task<bool> TryAddUserAsync(UserAccount user, CancellationToken ct)
    {
        if (await db.Users.AnyAsync(u => u.Email == user.Email, ct))
        {
            return false;
        }

        var reader = await db.Readers.SingleOrDefaultAsync(r => r.Email == user.Email, ct);
        if (reader is null)
        {
            reader = Reader.Create(user.Email, user.DisplayName);
            db.Readers.Add(reader);
        }

        user.UseReaderId(reader.Id);
        db.Users.Add(user);

        try
        {
            await db.SaveChangesAsync(ct);
            return true;
        }
        catch (DbUpdateException)
        {
            // Another request may have registered the same email a moment ago.
            db.ChangeTracker.Clear();
            if (await db.Users.AnyAsync(u => u.Email == user.Email, ct))
            {
                return false;
            }

            throw;
        }
    }

    public async Task RecordFailedLoginAsync(
        Guid userId, int limit, DateTimeOffset lockedUntil, CancellationToken ct)
    {
        // Updates run inside the database, so parallel guesses are all counted.
        await db.Users.Where(u => u.Id == userId).ExecuteUpdateAsync(
            s => s.SetProperty(u => u.FailedLogins, u => u.FailedLogins + 1), ct);

        await db.Users.Where(u => u.Id == userId && u.FailedLogins >= limit).ExecuteUpdateAsync(
            s => s.SetProperty(u => u.LockedUntil, (DateTimeOffset?)lockedUntil)
                .SetProperty(u => u.FailedLogins, 0),
            ct);
    }

    public Task ResetFailedLoginsAsync(Guid userId, CancellationToken ct) =>
        db.Users.Where(u => u.Id == userId).ExecuteUpdateAsync(
            s => s.SetProperty(u => u.FailedLogins, 0)
                .SetProperty(u => u.LockedUntil, (DateTimeOffset?)null),
            ct);

    public async Task AddTokenAsync(RefreshToken token, CancellationToken ct)
    {
        db.RefreshTokens.Add(token);
        await db.SaveChangesAsync(ct);
    }

    public Task<RefreshToken?> FindTokenAsync(string tokenHash, CancellationToken ct) =>
        db.RefreshTokens.AsNoTracking().SingleOrDefaultAsync(t => t.TokenHash == tokenHash, ct);

    public async Task<bool> TryRotateAsync(
        Guid oldTokenId, RefreshToken next, DateTimeOffset now, CancellationToken ct)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(ct);

        // Only one request can revoke the old token. A second one changes no rows.
        var claimed = await db.RefreshTokens
            .Where(t => t.Id == oldTokenId && t.RevokedAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevokedAt, (DateTimeOffset?)now), ct);

        if (claimed == 0)
        {
            return false;
        }

        await AddTokenAsync(next, ct);
        await transaction.CommitAsync(ct);
        return true;
    }

    public Task RevokeSessionAsync(Guid sessionId, DateTimeOffset now, CancellationToken ct) =>
        db.RefreshTokens
            .Where(t => t.SessionId == sessionId && t.RevokedAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevokedAt, (DateTimeOffset?)now), ct);
}