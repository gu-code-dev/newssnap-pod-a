namespace NewsSnap.Domain.Entities;

public sealed class Comment
{
    public const int MaxTextLength = 1000;

    public Guid Id { get; private set; }

    public Guid StoryId { get; private set; }

    public Guid ReaderId { get; private set; }

    public string Text { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? RemovedAt { get; private set; }

    public bool IsRemoved => RemovedAt is not null;

    private Comment(Guid storyId, Guid readerId, string text)
    {
        Id = Guid.NewGuid();
        StoryId = storyId;
        ReaderId = readerId;
        Text = text;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public static Comment Create(Guid storyId, Guid readerId, string text)
    {
        if (storyId == Guid.Empty)
        {
            throw new ArgumentException("Story id is required.", nameof(storyId));
        }

        if (readerId == Guid.Empty)
        {
            throw new ArgumentException("Reader id is required.", nameof(readerId));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(text);

        text = text.Trim();

        if (text.Length > MaxTextLength)
        {
            throw new ArgumentException(
                $"Comment text must be {MaxTextLength} characters or fewer.",
                nameof(text));
        }

        return new Comment(storyId, readerId, text);
    }

    public void Remove()
    {
        RemovedAt ??= DateTimeOffset.UtcNow;
    }
}
