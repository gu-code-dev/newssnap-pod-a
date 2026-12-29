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

    [Fact]
    public void Create_InitializesFeedHealthCounters()
    {
        var source = Source.Create(
            "BBC",
            "https://example.com/feed");

        Assert.Equal(0, source.ConsecutiveFailures);
        Assert.Null(source.LastSuccessAt);
    }

    [Fact]
    public void RecordFailure_IncrementsFailureCounter()
    {
        var source = Source.Create(
            "BBC",
            "https://example.com/feed");

        source.RecordFailure();

        Assert.Equal(1, source.ConsecutiveFailures);
        Assert.Equal(SourceHealth.Degraded, source.Health);
    }

    [Fact]
    public void RecordFailure_MultipleFailures_IncrementsCounter()
    {
        var source = Source.Create(
            "BBC",
            "https://example.com/feed");

        for (int i = 0; i < 5; i++)
        {
            source.RecordFailure();
        }

        Assert.Equal(5, source.ConsecutiveFailures);
    }

    [Fact]
    public void RecordSuccess_ResetsFailureCounter()
    {
        var source = Source.Create(
            "BBC",
            "https://example.com/feed");

        source.RecordFailure();
        source.RecordFailure();

        source.RecordSuccess();

        Assert.Equal(0, source.ConsecutiveFailures);
        Assert.Equal(SourceHealth.Healthy, source.Health);
        Assert.NotNull(source.LastSuccessAt);
    }

    [Fact]
    public void RecordFailure_PreservesLastSuccessAt()
    {
        var source = Source.Create(
            "BBC",
            "https://example.com/feed");

        source.RecordSuccess();

        var lastSuccess = source.LastSuccessAt;

        source.RecordFailure();

        Assert.Equal(lastSuccess, source.LastSuccessAt);
        Assert.Equal(1, source.ConsecutiveFailures);
    }
}