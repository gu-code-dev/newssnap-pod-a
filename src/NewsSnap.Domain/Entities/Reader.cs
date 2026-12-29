namespace NewsSnap.Domain.Entities;

public sealed class Reader
{
    public Guid Id { get; private set; }

    public string Email { get; private set; }

    public string DisplayName { get; private set; }

    private Reader(string email, string displayName)
    {
        Id = Guid.NewGuid();
        Email = email;
        DisplayName = displayName;
    }

    public static Reader Create(string email, string displayName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        ArgumentException.ThrowIfNullOrWhiteSpace(displayName);

        email = email.Trim();
        displayName = displayName.Trim();

        if (!email.Contains('@') || email.Any(char.IsWhiteSpace))
        {
            throw new ArgumentException("Invalid email address.", nameof(email));
        }

        return new Reader(email, displayName);
    }
}