namespace NewsSnap.Infrastructure.Identity;

public sealed class UserAccount
{
    private UserAccount()
    {
    }

    public UserAccount(string email, string displayName, string role)
    {
        Id = Guid.NewGuid();
        Email = email;
        DisplayName = displayName;
        Role = role;
    }

    // Same value as the Reader's Id, so later features can link the two.
    public Guid Id { get; private set; }

    public string Email { get; private set; } = "";

    public string DisplayName { get; private set; } = "";

    public string Role { get; private set; } = UserRoles.Reader;

    public string PasswordHash { get; private set; } = "";

    public int FailedLogins { get; set; }

    public DateTimeOffset? LockedUntil { get; set; }

    public void SetPasswordHash(string hash) => PasswordHash = hash;

    public void UseReaderId(Guid readerId) => Id = readerId;

    public bool IsLocked(DateTimeOffset now) => LockedUntil > now;
}