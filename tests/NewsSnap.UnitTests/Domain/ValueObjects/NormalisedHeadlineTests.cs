using NewsSnap.Domain.ValueObjects;

namespace NewsSnap.UnitTests.Domain.ValueObjects;

public class NormalisedHeadlineTests
{
    [Theory]
    [InlineData("RBI Holds Rates!", "rbi holds rates")]
    [InlineData("RBI HOLDS RATES", "rbi holds rates")]
    [InlineData("  RBI   Holds Rates  ", "rbi holds rates")]
    [InlineData("RBI-Holds-Rates", "rbi holds rates")]
    [InlineData("Hello, World!", "hello world")]
    [InlineData("आरबीआई ने दरें रखीं!", "आरबीआई ने दरें रखीं")]
    [InlineData("भारत   की   खबर", "भारत की खबर")]
    public void Create_ShouldNormaliseHeadline(
        string input, string expected)
    {
        var result = NormalisedHeadline.Create(input);

        Assert.Equal(expected, result.Value);
    }
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WhenInputIsEmpty_ThrowsArgumentException(string input)
    {
        Assert.Throws<ArgumentException>(
            () => NormalisedHeadline.Create(input));
    }

    [Fact]
    public void Create_WhenInputIsNull_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(
            () => NormalisedHeadline.Create(null!));
    }
}