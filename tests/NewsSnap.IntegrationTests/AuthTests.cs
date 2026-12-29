using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

using NewsSnap.Api.Auth;
using NewsSnap.Infrastructure.Identity;

namespace NewsSnap.IntegrationTests;

public class AuthTests(FeedDbFixture db) : IClassFixture<FeedDbFixture>
{
    private const string Password = "Test_Password_123!";

    [Fact]
    public async Task Me_NoToken_Returns401()
    {
        var response = await db.Client.GetAsync("/api/v1/auth/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Me_ValidToken_ReturnsReader()
    {
        var tokens = await RegisterAndLoginAsync("me@test.local");
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/auth/me");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokens.AccessToken);

        var response = await db.Client.SendAsync(request);
        var user = await response.Content.ReadFromJsonAsync<UserDto>();

        Assert.Equal(UserRoles.Reader, user!.Role);
    }

    [Fact]
    public async Task Refresh_ReusedToken_EndsSession()
    {
        var first = await RegisterAndLoginAsync("reuse@test.local");
        var rotated = await RefreshAsync(first.RefreshToken);
        var second = await rotated.Content.ReadFromJsonAsync<AuthTokens>();

        var reuse = await RefreshAsync(first.RefreshToken);
        var afterReuse = await RefreshAsync(second!.RefreshToken);

        Assert.Equal(HttpStatusCode.Unauthorized, reuse.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, afterReuse.StatusCode);
    }

    [Fact]
    public async Task Refresh_AfterLogout_Returns401()
    {
        var tokens = await RegisterAndLoginAsync("logout@test.local");
        await db.Client.PostAsJsonAsync("/api/v1/auth/logout", new RefreshRequest(tokens.RefreshToken));

        var response = await RefreshAsync(tokens.RefreshToken);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_AfterFiveFailures_IsLocked()
    {
        const string email = "lock@test.local";
        await RegisterAndLoginAsync(email);
        for (var i = 0; i < AuthService.MaxFailedLogins; i++)
        {
            await LoginAsync(email, "wrong-password");
        }

        var response = await LoginAsync(email, Password);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private async Task<AuthTokens> RegisterAndLoginAsync(string email)
    {
        var created = await db.Client.PostAsJsonAsync(
            "/api/v1/auth/register", new RegisterRequest(email, "Test", Password));
        created.EnsureSuccessStatusCode();
        var response = await LoginAsync(email, Password);
        return (await response.Content.ReadFromJsonAsync<AuthTokens>())!;
    }

    private Task<HttpResponseMessage> LoginAsync(string email, string password) =>
        db.Client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest(email, password));

    private Task<HttpResponseMessage> RefreshAsync(string token) =>
        db.Client.PostAsJsonAsync("/api/v1/auth/refresh", new RefreshRequest(token));
}