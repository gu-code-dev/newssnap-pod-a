namespace NewsSnap.Infrastructure.Identity;

public interface IAuthStore
{
    Task<UserAccount?> FindByEmailAsync(string email, CancellationToken ct);

    Task<UserAccount?> FindByIdAsync(Guid id, CancellationToken ct);

    Task<bool> TryAddUserAsync(UserAccount user, CancellationToken ct);

    Task RecordFailedLoginAsync(Guid userId, int limit, DateTimeOffset lockedUntil, CancellationToken ct);

    Task ResetFailedLoginsAsync(Guid userId, CancellationToken ct);

    Task AddTokenAsync(RefreshToken token, CancellationToken ct);

    Task<RefreshToken?> FindTokenAsync(string tokenHash, CancellationToken ct);

    Task<bool> TryRotateAsync(Guid oldTokenId, RefreshToken next, DateTimeOffset now, CancellationToken ct);

    Task RevokeSessionAsync(Guid sessionId, DateTimeOffset now, CancellationToken ct);
}