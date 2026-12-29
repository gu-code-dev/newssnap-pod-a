using System.Runtime.CompilerServices;
using System.Security.Cryptography;

namespace NewsSnap.IntegrationTests;

internal static class TestSettings
{
    // The API refuses to start without a signing key, so tests get a random one.
    [ModuleInitializer]
    internal static void Init() => Environment.SetEnvironmentVariable(
        "Jwt__SigningKey", Convert.ToBase64String(RandomNumberGenerator.GetBytes(48)));
}