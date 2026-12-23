
using NewsSnap.Domain.Entities;
using NewsSnap.Domain.Enums;

namespace NewsSnap.UnitTests.Domain.Entities;

public class SourceTests
{
    [Fact]
    public void Create_WithValidData_CreatesSource()
    {
        var source = Source.Create(
            "BBC",
            "https://feeds.bbci.co.uk/news/rss.xml");

        Assert.NotEqual(Guid.Empty, source.Id);
        Assert.Equal("BBC", source.Name);
        Assert.Equal(SourceHealth.Healthy, source.Health);
    }

    [Fact]
    public void Create_WithEmptyName_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() =>
            Source.Create("", "https://example.com/feed"));
    }

    [Fact]
    public void Create_WithInvalidFeedUrl_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() =>
            Source.Create("BBC", "invalid-url"));
    }

    [Fact]
    public void UpdateHealth_ChangesSourceHealth()
    {
        var source = Source.Create(
            "BBC",
            "https://feeds.bbci.co.uk/news/rss.xml");

        source.UpdateHealth(SourceHealth.Degraded);

        Assert.Equal(SourceHealth.Degraded, source.Health);
    }
}