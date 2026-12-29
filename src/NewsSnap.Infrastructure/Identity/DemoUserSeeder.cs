namespace NewsSnap.Infrastructure.Identity;

public static class DemoUserSeeder
{
    public static async Task SeedAsync(AuthService auth, string password, CancellationToken ct = default)
    {
        foreach (var role in new[] { UserRoles.Reader, UserRoles.Editor, UserRoles.Admin })
        {
            // Returns null when the user already exists, so running this twice is safe.
            await auth.RegisterAsync($"{role.ToLowerInvariant()}@demo.local", $"Demo {role}", password, role, ct);
        }
    }
}