using NewsSnap.Infrastructure.Identity;

namespace NewsSnap.Api.Auth;

public sealed record UserDto(Guid Id, string Email, string DisplayName, string Role)
{
    public static UserDto From(UserAccount user) => new(user.Id, user.Email, user.DisplayName, user.Role);
}