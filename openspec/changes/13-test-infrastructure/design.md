# Design

## Context

Auf `main` gibt es noch kein Backend. PR #11 (Issue #6) bringt `backend/Kupido.Api` und ein minimales `backend/Kupido.Tests` mit `WebApplicationFactory<Program>`, aber ohne Datenbank und ohne Authentifizierung. Die Authentifizierung (JWT) kommt mit Issue #12 (AP 3.1). Diese Change baut auf #6 auf und darf nicht auf #12 warten müssen.

## Goals / Non-Goals

**Goals:**
- Ein Einstiegspunkt (`KupidoApiFactory`), den alle Teams für Integrationstests nutzen.
- Test-Benutzer ohne echten Login-Flow (kein Passwort, kein Token-Handling im Test).

**Non-Goals:**
- Kein Ersatz für echte Login-Tests; die schreibt das Auth-Team gegen den echten JWT-Flow.
- Keine Testdaten-Builder für fachliche Entitäten (Inserate etc.); die ergänzen die Teams bei Bedarf.

## Decisions

### Testdatenbank: Testcontainers PostgreSQL
`KupidoApiFactory : WebApplicationFactory<Program>, IAsyncLifetime` startet einmal pro Testlauf einen `PostgreSqlContainer`, ersetzt den Connection-String der App und wendet alle EF-Core-Migrations an.
- Alternative EF InMemory/SQLite: verworfen, weil Unique-Constraints, Migrations und SQL-Verhalten von PostgreSQL abweichen.
- Alternative Compose-Postgres: verworfen, weil Tests dann vom manuellen Start abhängen und die Dev-Datenbank gefährden.

### Isolation zwischen Tests: Respawn
Alle Integrationstests liegen in einer xUnit-Collection `Integration` mit gemeinsamer Factory (ein Container). Vor jedem Test setzt `Respawn` alle Tabellen außer `__EFMigrationsHistory` zurück. Das ist schneller als ein Container pro Testklasse. Nachteil: Integrationstests laufen innerhalb der Collection nacheinander.

### Test-User-Helper: eigenes Authentifizierungsschema „Test“
Die Factory registriert in `ConfigureTestServices` einen `TestAuthHandler` und setzt ihn als Default-Schema. Er liest die Header `X-Test-User-Id` (und optional `X-Test-User-Name`) und erzeugt daraus einen `ClaimsPrincipal` mit `ClaimTypes.NameIdentifier`. Ohne Header gibt er `NoResult` zurück → 401.
API:
- `factory.CreateClientAsUser(TestUser user)` → `HttpClient` mit Headern
- `factory.CreateAnonymousClient()`
- `await factory.CreateTestUserAsync(name?)` → legt den Benutzer in der Datenbank an (sobald die User-Entität aus #12 existiert) und liefert `TestUser { Id, Name }`. Bis dahin wird nur eine ID erzeugt.
Damit hängen fachliche Tests nur von der Claim-ID ab, wie sie auch der echte JWT-Handler aus #12 liefern muss (`NameIdentifier` = User-Id). Diese Erwartung wird in `docs/testing.md` festgehalten und mit dem Auth-Team abgestimmt.
- Alternative echte JWTs im Test erzeugen: verworfen, weil das an Schlüssel und Format aus #12 koppelt.

### Nachweis-Endpunkt nur im Test
Um den Helper zu testen, registriert das Testprojekt per `IStartupFilter` einen Endpunkt `GET /api/test/whoami` (mit `[Authorize]`), der nur in der Factory existiert. Die produktive API bekommt keinen zusätzlichen Endpunkt.

## API / Datenbank / Compose

- Keine produktiven Endpunkte, keine Entitäten, keine Migrations.
- `docker-compose.yml` bleibt unverändert; Tests starten ihren Container selbst.

## Risks / Trade-offs

- [Docker fehlt lokal] → Tests schlagen mit klarer Meldung fehl; `docs/testing.md` nennt Docker als Voraussetzung.
- [Test-Schema weicht vom echten JWT-Schema ab] → Fachliche Tests prüfen nur die User-Id; echte Login-Tests deckt #12 ab.
- [Sequentielle Integrationstests werden langsam] → Später optional mehrere Collections mit eigenem Container.
