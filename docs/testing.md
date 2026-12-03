# Backend-Tests

Gemeinsame Testinfrastruktur für alle Teams (REQ-NF-03, Issue #13). Alles liegt in `backend/Kupido.Tests/Infrastructure/`.

## Voraussetzungen

- .NET 10 SDK
- **Docker** läuft. Integrationstests starten pro Testlauf ein eigenes, wegwerfbares PostgreSQL (Testcontainers, Image wie in `docker-compose.yml`). Die Datenbank aus `docker compose` wird nie angefasst.

```bash
dotnet test backend                              # alle Tests
dotnet test backend --filter "Req=REQ-FAV-01"   # nur Tests einer Anforderung
```

## Coverage in CI

Bei jedem Pull Request gegen `main` misst der Job `Backend build and tests` im Workflow `Kupido CI` die Testabdeckung (REQ-NF-03, Issue #15). Details zum ganzen Workflow stehen in [docs/ci.md](ci.md).

- **Schwelle:** Mindestens 70 % der Zeilen in den fachlichen Services unter `backend/Kupido.Api/Services/` müssen von Tests ausgeführt werden. Interfaces und `JwtTokenService.cs` zählen nicht. Liegt der Wert darunter, wird der Check rot. Geprüft wird mit `scripts/service_coverage.py`.
- **Zusammenfassung:** Im PR unter **Checks → Kupido CI → Backend build and tests** steht in der Job-Übersicht z. B. `REQ-NF-03: 79/81 service lines (97.53%), required 70%.`
- **Bericht:** Auf der Seite des Workflow-Laufs unter **Artifacts** das Artefakt `backend-test-results` herunterladen. `coverage-report/index.html` ist der HTML-Bericht für alle Schichten (ohne Migrations); daneben liegen TRX- und Cobertura-Dateien.
- **Fehlschlagende Tests:** Der Check wird rot, Artefakt und HTML-Bericht werden trotzdem hochgeladen.

Lokal das Gleiche prüfen:

```bash
dotnet test backend --collect "XPlat Code Coverage" --results-directory /tmp/kupido-coverage
python3 -B scripts/service_coverage.py /tmp/kupido-coverage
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

Direkter Datenbankzugriff im Test (z. B. zum Anlegen von Testdaten, Beispiel in `Favorites/FavoritesApiTests.cs`):

```csharp
using var scope = Factory.Services.CreateScope();
var db = scope.ServiceProvider.GetRequiredService<KupidoDbContext>();
```

## Regeln

- Jeder Test hat `[Trait("Req", "REQ-...")]`. `TraceabilityTests` schlägt fehl, wenn ein Test keinen gültigen Req-Trait hat.
- Integrationstests laufen in der Collection `Integration` nacheinander. Reine Unit-Tests (ohne Factory) brauchen keine Basisklasse.
- Neue DbContexts der API werden automatisch erkannt und migriert, wenn sie per `AddDbContext` mit dem Connection-String `DefaultConnection` registriert sind.

## So funktioniert der Test-User

- `CreateTestUserAsync("anna")` legt über `UserTableTestUserSeeder` einen echten Eintrag in `Users` an: `Guid`-Id, eindeutige E-Mail `anna-xxxxxxxx@test.kupido.local`, Passwort `TestUser.Password`. Damit funktionieren Fremdschlüssel auf `Users`, `/api/auth/me` und auch ein echter Login über `POST /api/auth/login`.
- `CreateClientAsUser(user)` setzt die Header `X-Test-User-Id` und `X-Test-User-Email`.
- `TestAuthHandler` (Schema `Test`) macht daraus einen angemeldeten Benutzer und ist in Tests das Standard-Schema. Ohne Header → 401.
- Der Benutzer hat die Claims aus `TestUser.ToClaims()`: `ClaimTypes.NameIdentifier` = User-Id und `ClaimTypes.Email`. Genau das sieht die App auch beim echten JWT aus #12, weil JwtBearer `sub`/`email` auf diese Typen abbildet. `TestUserHelperTests.TestUserClaims_MatchClaimsOfRealJwt` prüft das bei jedem Testlauf.
- Fachlicher Code liest die User-Id mit `User.TryGetUserId(out var id)` (`Kupido.Api.Extensions`). Dann funktioniert er mit Test-User und echtem Login gleich.
- Die Test-Endpunkte unter `/api/test/whoami` existieren nur in Tests.

## Anbindung an den echten Login

Erledigt mit Issue #17:

- `UserTableTestUserSeeder` ist in `KupidoApiFactory` als Standard-`ITestUserSeeder` registriert. Ein Test kann ihn mit `WithWebHostBuilder` durch einen eigenen Seeder ersetzen.
- `KupidoApiFactory` setzt einen festen Test-Schlüssel `Jwt:Key`, damit `POST /api/auth/login` im Test Tokens ausstellt.
- Ändert sich der Inhalt des JWT in `JwtTokenService`, schlägt `TestUserClaims_MatchClaimsOfRealJwt` fehl. Dann `TestUser.ToClaims()` anpassen.
- Die App registriert ihr JWT-Schema normal. `AddTestAuthentication()` setzt das Test-Schema per `PostConfigure` als Standard. Endpunkte, die ein Schema explizit erzwingen (`[Authorize(AuthenticationSchemes = "Bearer")]`), umgehen den Test-User. Dafür besser Policies ohne festes Schema verwenden.

Echte Login-Tests (Registrierung, Passwort, Token) laufen gegen den echten Flow mit einem anonymen Client.
