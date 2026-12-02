using System.Security.Claims;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace Kupido.Tests.Infrastructure;

/// <summary>Ein Benutzer, als der ein Test Anfragen stellt.</summary>
public sealed record TestUser(string Id, string UserName, string Email)
{
    public static TestUser Create(string? userName = null)
    {
        var id = Guid.NewGuid().ToString();
        var name = userName ?? $"test-{id[..8]}";
        return new TestUser(id, name, $"{name}@test.kupido.local");
    }

    /// <summary>
    /// Claims, die der echte Login für diesen Benutzer liefern würde.
    /// Einzige Stelle, die an das Token-Format aus #12 (Registrierung &amp; Login) angepasst werden muss.
    /// </summary>
    public IEnumerable<Claim> ToClaims() =>
    [
        new(ClaimTypes.NameIdentifier, Id),
        new(ClaimTypes.Name, UserName),
        new(ClaimTypes.Email, Email),
    ];
}

/// <summary>
/// Erweiterungspunkt für den echten Login (#12): legt einen Test-Benutzer in der Datenbank an
/// und gibt ihn mit der tatsächlich vergebenen Id zurück.
/// Registrierung in <see cref="KupidoApiFactory"/> per
/// <c>services.AddScoped&lt;ITestUserSeeder, ...&gt;()</c>. Ohne Seeder existiert der Benutzer nur als Claims.
/// </summary>
public interface ITestUserSeeder
{
    Task<TestUser> SeedAsync(TestUser requested, CancellationToken cancellationToken);
}

/// <summary>Test-User-Helper (REQ-NF-03). Funktioniert mit jeder von <see cref="KupidoApiFactory"/> abgeleiteten Factory.</summary>
public static class TestUserFactoryExtensions
{
    /// <summary>Erzeugt einen Test-Benutzer; ist ein <see cref="ITestUserSeeder"/> registriert, wird er dort angelegt.</summary>
    public static async Task<TestUser> CreateTestUserAsync(
        this WebApplicationFactory<Program> factory,
        string? userName = null,
        CancellationToken cancellationToken = default)
    {
        var user = TestUser.Create(userName);
        using var scope = factory.Services.CreateScope();
        var seeder = scope.ServiceProvider.GetService<ITestUserSeeder>();
        return seeder is null ? user : await seeder.SeedAsync(user, cancellationToken);
    }

    /// <summary>HTTP-Client, dessen Anfragen als <paramref name="user"/> angemeldet sind.</summary>
    public static HttpClient CreateClientAsUser(this WebApplicationFactory<Program> factory, TestUser user)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add(TestAuthHandler.UserIdHeader, user.Id);
        client.DefaultRequestHeaders.Add(TestAuthHandler.UserNameHeader, user.UserName);
        client.DefaultRequestHeaders.Add(TestAuthHandler.EmailHeader, user.Email);
        return client;
    }

    /// <summary>HTTP-Client ohne Anmeldung; geschützte Endpunkte antworten mit 401.</summary>
    public static HttpClient CreateAnonymousClient(this WebApplicationFactory<Program> factory) =>
        factory.CreateClient();
}
