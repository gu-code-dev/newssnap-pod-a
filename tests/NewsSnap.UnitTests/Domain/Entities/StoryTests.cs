
using NewsSnap.Domain.Entities;
using NewsSnap.Domain.Enums;
using NewsSnap.Domain.Exceptions;

namespace NewsSnap.UnitTests.Domain.Entities;

public class StoryTests
{
    private static Article CreateArticle(
        string title,
        string link,
        string sourceName)
    {
        var source = Source.Create(
            sourceName,
            $"https://{sourceName.ToLower()}.com/feed");

        return Article.Create(
            source,
            title,
            link,
            DateTimeOffset.UtcNow);
    }

    [Fact]
    public void Create_WithArticle_CreatesStory()
    {
        var article = CreateArticle(
            "RBI Holds Rates",
            "https://bbc.com/news/1",
            "BBC");

        var story = Story.Create(article);

        Assert.NotEqual(Guid.Empty, story.Id);
        Assert.Single(story.Articles);
        Assert.Equal("rbi holds rates", story.Headline.Value);
    }

    [Fact]
    public void AddArticle_WithDifferentLink_AddsArticle()
    {
        var first = CreateArticle(
            "RBI Holds Rates",
            "https://bbc.com/news/1",
            "BBC");

        var second = CreateArticle(
            "RBI Keeps Rates Steady",
            "https://ndtv.com/news/2",
            "NDTV");

        var story = Story.Create(first);

        story.AddArticle(second);

        Assert.Equal(2, story.Articles.Count);
        Assert.Equal(2, story.Sources.Count);
    }
    [Fact]
    public void Create_NewStory_HasProcessingStatus()
    {
        var article = CreateArticle(
            "RBI Holds Rates",
            "https://bbc.com/news/1",
            "BBC");

        var story = Story.Create(article);

        Assert.Equal(StoryStatus.Processing, story.Status);
    }

    [Fact]
    public void MarkAsReady_WhenProcessing_ChangesStatusToReady()
    {
        var article = CreateArticle(
            "RBI Holds Rates",
            "https://bbc.com/news/1",
            "BBC");

        var story = Story.Create(article);

        story.MarkAsReady();

        Assert.Equal(StoryStatus.Ready, story.Status);
    }

    [Fact]
    public void MarkAsFailed_WhenProcessing_ChangesStatusToFailed()
    {
        var article = CreateArticle(
            "RBI Holds Rates",
            "https://bbc.com/news/1",
            "BBC");

        var story = Story.Create(article);

        story.MarkAsFailed();

        Assert.Equal(StoryStatus.Failed, story.Status);
    }

    [Fact]
    public void MarkAsFailed_WhenAlreadyReady_ThrowsException()
    {
        var article = CreateArticle(
            "RBI Holds Rates",
            "https://bbc.com/news/1",
            "BBC");

        var story = Story.Create(article);
        story.MarkAsReady();

        Assert.Throws<InvalidOperationException>(
            () => story.MarkAsFailed());
    }

    [Fact]
    public void MarkAsReady_WhenAlreadyFailed_ThrowsException()
    {
        var article = CreateArticle(
            "RBI Holds Rates",
            "https://bbc.com/news/1",
            "BBC");

        var story = Story.Create(article);
        story.MarkAsFailed();

        Assert.Throws<InvalidOperationException>(
            () => story.MarkAsReady());
    }

    [Theory]
    [InlineData("https://bbc.com/news/1")]
    [InlineData("HTTPS://BBC.COM/NEWS/1")]
    public void AddArticle_WithDuplicateLink_ThrowsException(string link)
    {
        var first = CreateArticle(
            "RBI Holds Rates",
            link,
            "BBC");

        var second = CreateArticle(
            "RBI Keeps Rates Steady",
            link,
            "NDTV");

        var story = Story.Create(first);

        Assert.Throws<DuplicateArticleException>(
            () => story.AddArticle(second));
    }

    [Fact]
    public void Create_WithNullArticle_ThrowsException()
    {
        Assert.Throws<ArgumentNullException>(
            () => Story.Create(null!));
    }

    [Fact]
    public void AddArticle_WithNullArticle_ThrowsException()
    {
        var article = CreateArticle(
            "RBI Holds Rates",
            "https://bbc.com/news/1",
            "BBC");

        var story = Story.Create(article);

        Assert.Throws<ArgumentNullException>(
            () => story.AddArticle(null!));
    }
}