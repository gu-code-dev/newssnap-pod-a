
using NewsSnap.Domain.Entities;
using NewsSnap.Domain.Enums;

namespace NewsSnap.UnitTests.Domain.Entities;

public class ArticleTests
{
    private static Source CreateSource()
    {
        return Source.Create(
            "BBC",
            "https://feeds.bbci.co.uk/news/rss.xml");
    }

    [Fact]
    public void Create_WithValidData_CreatesArticle()
    {
        var source = CreateSource();

        var article = Article.Create(
            source,
            "RBI Holds Rates!",
            "https://bbc.com/news/rbi",
            DateTimeOffset.UtcNow);

        Assert.NotEqual(Guid.Empty, article.Id);
        Assert.Equal(source, article.Source);
        Assert.Equal("RBI Holds Rates!", article.Title);
        Assert.Equal("rbi holds rates", article.NormalisedHeadline.Value);
    }

    [Fact]
    public void Create_WithNullSource_ThrowsException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            Article.Create(
                null!,
                "RBI Holds Rates",
                "https://bbc.com/news/rbi",
                DateTimeOffset.UtcNow));
    }

    [Fact]
    public void Create_WithEmptyTitle_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() =>
            Article.Create(
                CreateSource(),
                "",
                "https://bbc.com/news/rbi",
                DateTimeOffset.UtcNow));
    }

    [Fact]
    public void Create_WithInvalidLink_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() =>
            Article.Create(
                CreateSource(),
                "RBI Holds Rates",
                "invalid-url",
                DateTimeOffset.UtcNow));
    }
}