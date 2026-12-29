using System.Net;

using Microsoft.AspNetCore.Mvc.Testing;

namespace NewsSnap.IntegrationTests;

// These requests are rejected before any query, so no database is needed.
public class FeedValidationTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Theory]
    [InlineData("/api/v1/feed?pageSize=0", HttpStatusCode.BadRequest)]
    [InlineData("/api/v1/feed?cursor=abcd", HttpStatusCode.BadRequest)]
    [InlineData("/api/v1/search", HttpStatusCode.BadRequest)]
    [InlineData("/api/v1/stories/9999", HttpStatusCode.NotFound)]
    public async Task Get_BadRequest_ReturnsProblemDetails(string url, HttpStatusCode expected)
    {
        var response = await factory.CreateClient().GetAsync(url);

        Assert.Equal(expected, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }
}