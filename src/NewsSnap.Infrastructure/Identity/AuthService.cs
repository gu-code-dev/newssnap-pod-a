using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace NewsSnap.Infrastructure.Identity;

public sealed class AuthService(
    IAuthStore store,
    IPasswordHasher<UserAccount> hasher,
    IAccessTokenIssuer issuer,
    TimeProvider clock,
    ILogger<AuthService> logger)
{
    public const int MaxFailedLogins = 5;

    private static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);
    private static readonly TimeSpan RefreshLifetime = TimeSpan.FromDays(7);

    public async Task<UserAccount?> RegisterAsync(
        string email, string displayName, string password, string role, CancellationToken ct)
    {
        var user = new UserAccount(Normalise(email), displayName.Trim(), role);
        user.SetPasswordHash(hasher.HashPassword(user, password));
        return await store.TryAddUserAsync(user, ct) ? user : null;
    }

    public async Task<AuthTokens?> LoginAsync(string email, string password, CancellationToken ct)
    {
        var user = await store.FindByEmailAsync(Normalise(email), ct);
        var now = clock.GetUtcNow();

        if (user is null || user.IsLocked(now))
        {
            return null;
        }

        if (hasher.VerifyHashedPassword(user, user.PasswordHash, password) == PasswordVerificationResult.Failed)
        {
            await store.RecordFailedLoginAsync(user.Id, MaxFailedLogins, now + LockoutDuration, ct);
            logger.LogWarning("Failed login for user {UserId}", user.Id);
            return null;
        }

        await store.ResetFailedLoginsAsync(user.Id, ct);

        var value = RefreshToken.NewValue();
        await store.AddTokenAsync(
            new RefreshToken(user.Id, Guid.NewGuid(), RefreshToken.Hash(value), now + RefreshLifetime), ct);
        return new AuthTokens(issuer.Issue(user), value);
    }

    public async Task<AuthTokens?> RefreshAsync(string refreshToken, CancellationToken ct)
    {
        var current = await store.FindTokenAsync(RefreshToken.Hash(refreshToken), ct);
        var now = clock.GetUtcNow();

        if (current is null)
        {
            return null;
        }

        if (current.RevokedAt is not null)
        {
            await EndStolenSessionAsync(current, now, ct);
            return null;
        }

        var user = await store.FindByIdAsync(current.UserId, ct);
        if (current.ExpiresAt <= now || user is null)
        {
            return null;
        }

        var value = RefreshToken.NewValue();
        var next = new RefreshToken(
            user.Id, current.SessionId, RefreshToken.Hash(value), now + RefreshLifetime);

        if (!await store.TryRotateAsync(current.Id, next, now, ct))
        {
            await EndStolenSessionAsync(current, now, ct);
            return null;
        }

        return new AuthTokens(issuer.Issue(user), value);
    }

    public async Task LogoutAsync(string refreshToken, CancellationToken ct)
    {
        var current = await store.FindTokenAsync(RefreshToken.Hash(refreshToken), ct);
        if (current is not null)
        {
            await store.RevokeSessionAsync(current.SessionId, clock.GetUtcNow(), ct);
        }
    }

    public Task<UserAccount?> GetUserAsync(Guid id, CancellationToken ct) => store.FindByIdAsync(id, ct);

    private async Task EndStolenSessionAsync(RefreshToken token, DateTimeOffset now, CancellationToken ct)
    {
        await store.RevokeSessionAsync(token.SessionId, now, ct);
        logger.LogWarning("Refresh token reuse for user {UserId}; session ended", token.UserId);
    }

    private static string Normalise(string email) => email.Trim().ToLowerInvariant();
}