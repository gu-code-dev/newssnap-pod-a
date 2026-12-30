using System.Net;

using Microsoft.AspNetCore.Mvc.Testing;

using NewsSnap.Api.Middleware;

namespace NewsSnap.IntegrationTests;

public class ErrorHandlingTests(WebApplicationFactory<Program> factory) :
    IClassFixture<WebApplicationFactory<Program>>
{
    [Theory]
    [InlineData("reader@demo.local", "re***@demo.local")]
    [InlineData("ab@demo.local", "a***@demo.local")]
    [InlineData("not-an-email", "***")]
    [InlineData("", "")]
    public void MaskEmail_hides_the_local_part(string email, string expected) =>
        Assert.Equal(expected, LogMasking.MaskEmail(email));

    [Fact]
    public void MaskText_hides_every_email_in_a_sentence()
    {
        var masked = LogMasking.MaskText("Comment by reader@demo.local was removed");

        Assert.DoesNotContain("reader@demo.local", masked);
        Assert.Contains("re***@demo.local", masked);
    }

    [Fact]
    public async Task Correlation_id_is_echoed_back()
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add(
            CorrelationIdMiddleware.HeaderName, "test-123");

        var response = await client.GetAsync("/health/live");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(
            "test-123",
            response.Headers.GetValues(CorrelationIdMiddleware.HeaderName).Single());
    }

    [Fact]
    public async Task Correlation_id_is_created_when_missing()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/health/live");

        var correlationId =
            response.Headers.GetValues(CorrelationIdMiddleware.HeaderName).Single();
        Assert.False(string.IsNullOrWhiteSpace(correlationId));
    }

    [Fact]
    public async Task Unknown_route_returns_problem_details_without_a_stack_trace()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/v1/does-not-exist");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(
            "application/problem+json",
            response.Content.Headers.ContentType?.MediaType);
        Assert.DoesNotContain("at NewsSnap", body);
        Assert.DoesNotContain("StackTrace", body);
    }
}