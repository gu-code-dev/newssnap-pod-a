using NewsSnap.Application.Sources;

using Xunit;

namespace NewsSnap.UnitTests;

public sealed class FeedUrlGuardTests
{
    [Theory]
    [InlineData("http://192.168.1.10/feed")]
    [InlineData("http://10.0.0.5/feed")]
    [InlineData("http://172.16.0.1/feed")]
    [InlineData("http://127.0.0.1/feed")]
    [InlineData("http://169.254.169.254/feed")]
    [InlineData("http://[::1]/feed")]
    [InlineData("ftp://8.8.8.8/feed")]
    [InlineData("not a url")]
    public async Task IsSafeAsync_UnsafeUrl_ReturnsFalse(string url)
    {
        Assert.False(await FeedUrlGuard.IsSafeAsync(url, CancellationToken.None));
    }

    [Fact]
    public async Task IsSafeAsync_PublicAddress_ReturnsTrue()
    {
        Assert.True(await FeedUrlGuard.IsSafeAsync("https://8.8.8.8/feed", CancellationToken.None));
    }
}