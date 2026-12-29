using NewsSnap.Domain.Entities;

namespace NewsSnap.UnitTests.Domain.Entities;

public class SnapTests
{
    [Fact]
    public void Create_WithValidData_CreatesSnap()
    {
        var snap = Snap.Create("hi", "आज की बड़ी खबर");

        Assert.NotEqual(Guid.Empty, snap.Id);
        Assert.Equal("hi", snap.Language);
        Assert.Equal("आज की बड़ी खबर", snap.Text);
    }

    [Fact]
    public void Create_WithEmptyLanguage_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() =>
            Snap.Create("", "आज की बड़ी खबर"));
    }

    [Fact]
    public void Create_WithEmptyText_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() =>
            Snap.Create("hi", ""));
    }

    [Fact]
    public void Create_TrimsLanguageAndText()
    {
        var snap = Snap.Create(" hi ", " आज की बड़ी खबर ");

        Assert.Equal("hi", snap.Language);
        Assert.Equal("आज की बड़ी खबर", snap.Text);
    }
}