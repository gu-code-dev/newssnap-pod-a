using NewsSnap.Domain.Enums;
namespace NewsSnap.Domain.Entities;

public sealed class Interaction
{
    public Guid Id { get; private set; }

    public Guid ReaderId { get; private set; }

    public Guid StoryId { get; private set; }

    public InteractionType Type { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    private Interaction(
        Guid readerId,
        Guid storyId,
        InteractionType type)
    {
        Id = Guid.NewGuid();
        ReaderId = readerId;
        StoryId = storyId;
        Type = type;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public static Interaction Create(
        Reader reader,
        Story story,
        InteractionType type)
    {
        ArgumentNullException.ThrowIfNull(reader);
        ArgumentNullException.ThrowIfNull(story);

        if (!Enum.IsDefined(type))
        {
            throw new ArgumentOutOfRangeException(nameof(type));
        }

        return new Interaction(reader.Id, story.Id, type);
    }
}