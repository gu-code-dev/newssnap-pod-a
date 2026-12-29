using NewsSnap.Application.Feed;
using NewsSnap.Domain.Entities;

namespace NewsSnap.UnitTests;

public class FeedTests
{
    [Fact]
    public void Cursor_EncodeThenDecode_ReturnsSameValue()
    {
        var cursor = new FeedCursor(new DateTimeOffset(2026, 12, 1, 10, 0, 0, TimeSpan.Zero), Guid.NewGuid());

        Assert.True(FeedCursor.TryDecode(cursor.Encode(), out var decoded));
        Assert.Equal(cursor, decoded);
    }

    [Theory]
    [InlineData("")]
    [InlineData("not a cursor")]
    [InlineData("abcd")]
    public void Cursor_BadText_IsRejected(string value) =>
        Assert.False(FeedCursor.TryDecode(value, out _));

    [Theory]
    [InlineData("monsoon", "\"monsoon\"")]
    [InlineData("rain in Delhi", "\"rain\" AND \"Delhi\"")]
    [InlineData("\"exam\" OR *", "\"exam\"")]
    [InlineData("मानसून", "\"मानसून\"")]
    public void SearchTerms_ReaderText_BuildsSafeCondition(string text, string expected) =>
        Assert.Equal(expected, SearchTerms.Build(text));

    [Theory]
    [InlineData("the")]
    [InlineData("\"*()")]
    public void SearchTerms_NoUsableWord_ReturnsNull(string text) =>
        Assert.Null(SearchTerms.Build(text));

    [Fact]
    public void MarkAsReady_NewStory_SetsReadyAt()
    {
        var source = Source.Create("Campus", "https://example.com/rss");
        var story = Story.Create(Article.Create(source, "Exam dates", "https://example.com/1", DateTimeOffset.UtcNow));

        story.MarkAsReady();

        Assert.NotNull(story.ReadyAt);
    }
}