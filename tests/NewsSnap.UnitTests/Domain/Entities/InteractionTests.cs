
using NewsSnap.Domain.Entities;
using NewsSnap.Domain.Enums;

namespace NewsSnap.UnitTests.Domain.Entities;

public class InteractionTests
{
    private static Reader CreateReader()
    {
        return Reader.Create("test@gmail.com", "Test Reader");
    }

    private static Story CreateStory()
    {
        var source = Source.Create(
            "BBC",
            "https://www.bbc.com/news");

        var article = Article.Create(
            source,
            "Breaking News",
            "https://www.bbc.com/news/1",
            DateTimeOffset.UtcNow);

        return Story.Create(article);
    }

    [Fact]
    public void Create_WithValidDetails_CreatesInteraction()
    {
        var reader = CreateReader();
        var story = CreateStory();

        var interaction = Interaction.Create(
            reader, story, InteractionType.Like);

        Assert.Equal(reader.Id, interaction.ReaderId);
        Assert.Equal(story.Id, interaction.StoryId);
        Assert.Equal(InteractionType.Like, interaction.Type);
    }

    [Fact]
    public void Create_GeneratesUniqueIds()
    {
        var reader = CreateReader();
        var story = CreateStory();

        var first = Interaction.Create(
            reader, story, InteractionType.Like);

        var second = Interaction.Create(
            reader, story, InteractionType.Save);

        Assert.NotEqual(first.Id, second.Id);
    }

    [Theory]
    [InlineData(InteractionType.Like)]
    [InlineData(InteractionType.Save)]
    [InlineData(InteractionType.Share)]
    public void Create_WithValidType_SetsInteractionType(
        InteractionType type)
    {
        var interaction = Interaction.Create(
            CreateReader(), CreateStory(), type);

        Assert.Equal(type, interaction.Type);
    }

    [Fact]
    public void Create_SetsCreatedAt()
    {
        var before = DateTimeOffset.UtcNow;

        var interaction = Interaction.Create(
            CreateReader(), CreateStory(), InteractionType.Like);

        var after = DateTimeOffset.UtcNow;

        Assert.InRange(interaction.CreatedAt, before, after);
    }

    [Fact]
    public void Create_WhenReaderIsNull_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(
            () => Interaction.Create(
                null!, CreateStory(), InteractionType.Like));
    }

    [Fact]
    public void Create_WhenStoryIsNull_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(
            () => Interaction.Create(
                CreateReader(), null!, InteractionType.Like));
    }

    [Fact]
    public void Create_WhenTypeIsInvalid_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Interaction.Create(
                CreateReader(), CreateStory(), (InteractionType)999));
    }
}