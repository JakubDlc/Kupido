using System.Security.Claims;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace Kupido.Tests.Infrastructure;

/// <summary>Ein Benutzer, als der ein Test Anfragen stellt.</summary>
public sealed record TestUser(Guid Id, string Email)
{
    /// <summary>Passwort aller per <see cref="UserTableTestUserSeeder"/> angelegten Test-Benutzer (für echte Login-Tests).</summary>
    public const string Password = "Test-Passwort-123!";

    /// <param name="label">Lesbarer Teil der E-Mail, z. B. "anna". Die E-Mail bleibt trotzdem eindeutig.</param>
    public static TestUser Create(string? label = null)
    {
        var id = Guid.NewGuid();
        var prefix = string.IsNullOrWhiteSpace(label) ? "test" : label;
        return new TestUser(id, $"{prefix}-{id.ToString()[..8]}@test.kupido.local");
    }

    /// <summary>
    /// Claims, wie die App sie für einen echt eingeloggten Benutzer sieht.
    /// Der JWT aus <c>JwtTokenService</c> enthält <c>sub</c> und <c>email</c>; JwtBearer bildet sie
    /// (MapInboundClaims) auf <see cref="ClaimTypes.NameIdentifier"/> und <see cref="ClaimTypes.Email"/> ab.
    /// <c>TestUserHelperTests.TestUserClaims_MatchClaimsOfRealJwt</c> prüft, dass beide übereinstimmen.
    /// </summary>
    public IEnumerable<Claim> ToClaims() =>
    [
        new(ClaimTypes.NameIdentifier, Id.ToString()),
        new(ClaimTypes.Email, Email),
    ];
}

/// <summary>
/// Legt einen Test-Benutzer in der Datenbank an und gibt ihn mit der tatsächlich gespeicherten Id zurück.
/// Standard in <see cref="KupidoApiFactory"/>: <see cref="UserTableTestUserSeeder"/>.
/// </summary>
public interface ITestUserSeeder
{
    Task<TestUser> SeedAsync(TestUser requested, CancellationToken cancellationToken);
}

/// <summary>Test-User-Helper (REQ-NF-03). Funktioniert mit jeder von <see cref="KupidoApiFactory"/> abgeleiteten Factory.</summary>
public static class TestUserFactoryExtensions
{
    /// <summary>Erzeugt einen Test-Benutzer und legt ihn über den registrierten <see cref="ITestUserSeeder"/> in der Datenbank an.</summary>
    public static async Task<TestUser> CreateTestUserAsync(
        this WebApplicationFactory<Program> factory,
        string? label = null,
        CancellationToken cancellationToken = default)
    {
        var user = TestUser.Create(label);
        using var scope = factory.Services.CreateScope();
        var seeder = scope.ServiceProvider.GetService<ITestUserSeeder>();
        return seeder is null ? user : await seeder.SeedAsync(user, cancellationToken);
    }

    /// <summary>HTTP-Client, dessen Anfragen als <paramref name="user"/> angemeldet sind.</summary>
    public static HttpClient CreateClientAsUser(this WebApplicationFactory<Program> factory, TestUser user)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add(TestAuthHandler.UserIdHeader, user.Id.ToString());
        client.DefaultRequestHeaders.Add(TestAuthHandler.EmailHeader, user.Email);
        return client;
    }

    /// <summary>HTTP-Client ohne Anmeldung; geschützte Endpunkte antworten mit 401.</summary>
    public static HttpClient CreateAnonymousClient(this WebApplicationFactory<Program> factory) =>
        factory.CreateClient();
}
