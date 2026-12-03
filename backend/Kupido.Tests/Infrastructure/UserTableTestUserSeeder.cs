using Kupido.Api.Data;
using Kupido.Api.Entities;

namespace Kupido.Tests.Infrastructure;

/// <summary>
/// Legt Test-Benutzer in der echten <c>Users</c>-Tabelle an, damit Fremdschlüssel auf Users funktionieren
/// und sich der Benutzer auch über <c>POST /api/auth/login</c> mit <see cref="TestUser.Password"/> anmelden kann.
/// </summary>
public sealed class UserTableTestUserSeeder(KupidoDbContext db) : ITestUserSeeder
{
    // Geringer Work-Factor, damit Tests schnell bleiben; BCrypt.Verify liest ihn aus dem Hash.
    private static readonly Lazy<string> PasswordHash =
        new(() => BCrypt.Net.BCrypt.HashPassword(TestUser.Password, workFactor: 4));

    public async Task<TestUser> SeedAsync(TestUser requested, CancellationToken cancellationToken)
    {
        db.Users.Add(new User
        {
            Id = requested.Id,
            Email = requested.Email,
            NormalizedEmail = requested.Email.Trim().ToUpperInvariant(),
            PasswordHash = PasswordHash.Value,
            CreatedAtUtc = DateTime.UtcNow,
        });
        await db.SaveChangesAsync(cancellationToken);
        return requested;
    }
}
