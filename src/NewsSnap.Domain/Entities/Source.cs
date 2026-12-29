
using NewsSnap.Domain.Enums;

namespace NewsSnap.Domain.Entities;

public sealed class Source
{
    public Guid Id { get; private set; }

    public string Name { get; private set; }

    public string FeedUrl { get; private set; }

    public SourceHealth Health { get; private set; }

    public bool IsPaused { get; private set; }

    public bool IsRemoved { get; private set; }

    public DateTimeOffset? LastSuccessAt { get; private set; }

    public int ConsecutiveFailures { get; private set; }

    public void Pause() => IsPaused = true;

    public void Resume() => IsPaused = false;

    public void Remove() => IsRemoved = true;


    private Source(string name, string feedUrl)
    {
        Id = Guid.NewGuid();
        Name = name;
        FeedUrl = feedUrl;
        Health = SourceHealth.Healthy;
    }

    public static Source Create(string name, string feedUrl)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(feedUrl);

        if (!Uri.TryCreate(feedUrl, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp &&
             uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new ArgumentException(
                "Feed URL must be a valid HTTP or HTTPS URL.",
                nameof(feedUrl));
        }

        return new Source(name.Trim(), feedUrl);
    }

    public void UpdateHealth(SourceHealth health)
    {
        if (!Enum.IsDefined(health))
        {
            throw new ArgumentOutOfRangeException(nameof(health));
        }

        Health = health;
    }
    public void RecordSuccess()
    {
        LastSuccessAt = DateTimeOffset.UtcNow;
        ConsecutiveFailures = 0;
        Health = SourceHealth.Healthy;
    }

    public void RecordFailure()
    {
        ConsecutiveFailures++;
        Health = SourceHealth.Degraded;
    }
}