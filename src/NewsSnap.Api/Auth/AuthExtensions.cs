using System.Text;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

using NewsSnap.Infrastructure.Identity;

namespace NewsSnap.Api.Auth;

public static class AuthExtensions
{
    public static IServiceCollection AddNewsSnapAuth(this IServiceCollection services)
    {
        services.AddOptions<JwtSettings>()
            .BindConfiguration(JwtSettings.SectionName)
            .Validate(
                jwt => Encoding.UTF8.GetByteCount(jwt.SigningKey) >= 32,
                "Jwt:SigningKey needs at least 32 characters. Set it in user-secrets.")
            .ValidateOnStart();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtSettings>>((bearer, settings) =>
            {
                var jwt = settings.Value;
                bearer.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = jwt.Issuer,
                    ValidAudience = jwt.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SigningKey)),
                    ClockSkew = TimeSpan.FromSeconds(30)
                };
            });
        services.AddAuthorization();

        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<IPasswordHasher<UserAccount>, PasswordHasher<UserAccount>>();
        services.AddSingleton<IAccessTokenIssuer, TokenService>();
        services.AddScoped<IAuthStore, EfAuthStore>();
        services.AddScoped<AuthService>();
        return services;
    }
}