# Backend-Tests

Gemeinsame Testinfrastruktur für alle Teams (REQ-NF-03, Issue #13). Alles liegt in `backend/Kupido.Tests/Infrastructure/`.

## Voraussetzungen

- .NET 10 SDK
- **Docker** läuft. Integrationstests starten pro Testlauf ein eigenes, wegwerfbares PostgreSQL (Testcontainers, Image wie in `docker-compose.yml`). Die Datenbank aus `docker compose` wird nie angefasst.

```bash
dotnet test backend                              # alle Tests
dotnet test backend --filter "Req=REQ-FAV-01"   # nur Tests einer Anforderung
```

## Einen Integrationstest schreiben

Testklasse von `IntegrationTest` ableiten. Damit bekommt sie die gemeinsame `KupidoApiFactory`, und vor jedem Test wird die Datenbank geleert (Migrations-Historie bleibt).

```csharp
using Kupido.Tests.Infrastructure;

public sealed class FavoritesTests(KupidoApiFactory factory) : IntegrationTest(factory)
{
    [Fact, Trait("Req", "REQ-FAV-01")]
    public async Task GetFavorites_WithoutLogin_Returns401()
    {
        using var client = Factory.CreateAnonymousClient();
        using var response = await client.GetAsync("/api/favorites");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact, Trait("Req", "REQ-FAV-01")]
    public async Task GetFavorites_AsUser_Returns200()
    {
        var user = await Factory.CreateTestUserAsync("anna");
        using var client = Factory.CreateClientAsUser(user);
        using var response = await client.GetAsync("/api/favorites");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
```

Für 403-Tests einfach zwei Benutzer anlegen (`CreateTestUserAsync` zweimal) und mit dem Client des einen auf die Ressource des anderen zugreifen.

Direkter Datenbankzugriff im Test (z. B. zum Anlegen von Testdaten):

```csharp
using var scope = Factory.Services.CreateScope();
var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
```

## Regeln

- Jeder Test hat `[Trait("Req", "REQ-...")]`. `TraceabilityTests` schlägt fehl, wenn ein Test keinen gültigen Req-Trait hat.
- Integrationstests laufen in der Collection `Integration` nacheinander. Reine Unit-Tests (ohne Factory) brauchen keine Basisklasse.
- Neue DbContexts der API werden automatisch erkannt und migriert, wenn sie per `AddDbContext` mit dem Connection-String `DefaultConnection` registriert sind.

## So funktioniert der Test-User

- `CreateClientAsUser(user)` setzt die Header `X-Test-User-Id`, `X-Test-User-Name`, `X-Test-User-Email`.
- `TestAuthHandler` (Schema `Test`) macht daraus einen angemeldeten Benutzer und ist in Tests das Standard-Schema. Ohne Header → 401.
- Der Benutzer hat die Claims aus `TestUser.ToClaims()`: `ClaimTypes.NameIdentifier` = User-Id, `ClaimTypes.Name`, `ClaimTypes.Email`.
- Fachlicher Code liest die User-Id **nur** aus `ClaimTypes.NameIdentifier`. Dann funktioniert er mit Test-User und echtem Login gleich.
- Der Test-Endpunkt `GET /api/test/whoami` existiert nur in Tests.

## Anbindung an den echten Login (für Issue #12)

Sobald es die User-Entität gibt:

1. Im Testprojekt einen `ITestUserSeeder` schreiben, der den Benutzer in der User-Tabelle anlegt und ihn mit der echten Id zurückgibt:
   ```csharp
   public sealed class UserTableSeeder(AppDbContext db) : ITestUserSeeder
   {
       public async Task<TestUser> SeedAsync(TestUser requested, CancellationToken ct)
       {
           var user = new User { UserName = requested.UserName, Email = requested.Email /* , PasswordHash = ... */ };
           db.Users.Add(user);
           await db.SaveChangesAsync(ct);
           return requested with { Id = user.Id.ToString() };
       }
   }
   ```
2. In `KupidoApiFactory.ConfigureWebHost` registrieren: `services.AddScoped<ITestUserSeeder, UserTableSeeder>();`
3. Liefert das JWT andere Claim-Typen als `NameIdentifier`/`Name`/`Email`, nur `TestUser.ToClaims()` anpassen.
4. Die App kann ihr JWT-Schema normal registrieren. `AddTestAuthentication()` setzt das Test-Schema per `PostConfigure` trotzdem als Standard. Endpunkte, die ein Schema explizit erzwingen (`[Authorize(AuthenticationSchemes = "Bearer")]`), umgehen den Test-User. Dafür besser Policies ohne festes Schema verwenden.

Echte Login-Tests (Registrierung, Passwort, Token) schreibt das Auth-Team gegen den echten Flow mit einem anonymen Client.
