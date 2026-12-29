using System.Security.Claims;

using FluentValidation;
using FluentValidation.Results;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using NewsSnap.Infrastructure.Identity;

namespace NewsSnap.Api.Auth;

[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController(
    AuthService auth,
    IValidator<RegisterRequest> registerValidator,
    IValidator<LoginRequest> loginValidator,
    IValidator<RefreshRequest> refreshValidator) : ControllerBase
{
    [HttpPost("register")]
    [ProducesResponseType<UserDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register(RegisterRequest request, CancellationToken ct)
    {
        var result = await registerValidator.ValidateAsync(request, ct);
        if (!result.IsValid)
        {
            return Invalid(result);
        }

        // Public sign-up always creates a Reader. A caller cannot choose a role.
        var user = await auth.RegisterAsync(
            request.Email, request.DisplayName, request.Password, UserRoles.Reader, ct);
        return user is null
            ? Problem(statusCode: StatusCodes.Status409Conflict, title: "Email already registered")
            : StatusCode(StatusCodes.Status201Created, UserDto.From(user));
    }

    [HttpPost("login")]
    [ProducesResponseType<AuthTokens>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken ct)
    {
        var result = await loginValidator.ValidateAsync(request, ct);
        if (!result.IsValid)
        {
            return Invalid(result);
        }

        var tokens = await auth.LoginAsync(request.Email, request.Password, ct);
        return tokens is null ? Denied("Invalid credentials") : Ok(tokens);
    }

    [HttpPost("refresh")]
    [ProducesResponseType<AuthTokens>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Refresh(RefreshRequest request, CancellationToken ct)
    {
        var result = await refreshValidator.ValidateAsync(request, ct);
        if (!result.IsValid)
        {
            return Invalid(result);
        }

        var tokens = await auth.RefreshAsync(request.RefreshToken, ct);
        return tokens is null ? Denied("Invalid refresh token") : Ok(tokens);
    }

    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Logout(RefreshRequest request, CancellationToken ct)
    {
        var result = await refreshValidator.ValidateAsync(request, ct);
        if (!result.IsValid)
        {
            return Invalid(result);
        }

        await auth.LogoutAsync(request.RefreshToken, ct);
        return NoContent();
    }

    [Authorize]
    [HttpGet("me")]
    [ProducesResponseType<UserDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Me(CancellationToken ct)
    {
        var user = Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id)
            ? await auth.GetUserAsync(id, ct)
            : null;
        return user is null ? Denied("Unknown user") : Ok(UserDto.From(user));
    }

    private ObjectResult Denied(string title) =>
        Problem(statusCode: StatusCodes.Status401Unauthorized, title: title);

    private ActionResult Invalid(ValidationResult result) =>
        ValidationProblem(new ValidationProblemDetails(result.ToDictionary()));
}