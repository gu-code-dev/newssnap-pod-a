
using NewsSnap.Domain.Entities;

namespace NewsSnap.UnitTests.Domain.Entities;

public class ReaderTests
{
    [Fact]
    public void Create_WithValidDetails_CreatesReader()
    {
        var reader = Reader.Create("test@gmail.com", "Ashwani");

        Assert.Equal("test@gmail.com", reader.Email);
        Assert.Equal("Ashwani", reader.DisplayName);
    }

    [Fact]
    public void Create_GeneratesUniqueIds()
    {
        var reader1 = Reader.Create("one@gmail.com", "Reader One");
        var reader2 = Reader.Create("two@gmail.com", "Reader Two");

        Assert.NotEqual(reader1.Id, reader2.Id);
    }

    [Fact]
    public void Create_TrimsEmailAndDisplayName()
    {
        var reader = Reader.Create("  test@gmail.com  ", "  Ashwani  ");

        Assert.Equal("test@gmail.com", reader.Email);
        Assert.Equal("Ashwani", reader.DisplayName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WhenEmailIsEmpty_ThrowsArgumentException(string email)
    {
        Assert.Throws<ArgumentException>(
            () => Reader.Create(email, "Ashwani"));
    }

    [Theory]
    [InlineData("invalid-email")]
    [InlineData("test email@gmail.com")]
    public void Create_WhenEmailIsInvalid_ThrowsArgumentException(string email)
    {
        Assert.Throws<ArgumentException>(
            () => Reader.Create(email, "Ashwani"));
    }

    [Fact]
    public void Create_WhenDisplayNameIsEmpty_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(
            () => Reader.Create("test@gmail.com", " "));
    }
}