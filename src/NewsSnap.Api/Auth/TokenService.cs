using System.Text;

using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

using NewsSnap.Infrastructure.Identity;

namespace NewsSnap.Api.Auth;

public sealed class TokenService(IOptions<JwtSettings> options, TimeProvider clock) : IAccessTokenIssuer
{
    private static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(15);

    public string Issue(UserAccount user)
    {
        var jwt = options.Value;
        var now = clock.GetUtcNow().UtcDateTime;
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SigningKey));

        return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = jwt.Issuer,
            Audience = jwt.Audience,
            IssuedAt = now,
            NotBefore = now,
            Expires = now + Lifetime,
            Claims = new Dictionary<string, object>
            {
                ["sub"] = user.Id.ToString(),
                ["role"] = user.Role
            },
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        });
    }
}