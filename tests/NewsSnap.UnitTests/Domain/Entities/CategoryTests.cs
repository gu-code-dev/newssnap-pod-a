
using NewsSnap.Domain.Entities;

namespace NewsSnap.UnitTests.Domain.Entities;

public class CategoryTests
{
    [Fact]
    public void Create_WithValidName_CreatesCategory()
    {
        var category = Category.Create("Technology");

        Assert.NotEqual(Guid.Empty, category.Id);
        Assert.Equal("Technology", category.Name);
    }

    [Fact]
    public void Create_WithEmptyName_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() =>
            Category.Create(""));
    }

    [Fact]
    public void Create_WithWhitespaceName_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() =>
            Category.Create("   "));
    }

    [Fact]
    public void Create_WithNameContainingSpaces_TrimsName()
    {
        var category = Category.Create(" Technology ");

        Assert.Equal("Technology", category.Name);
    }
}