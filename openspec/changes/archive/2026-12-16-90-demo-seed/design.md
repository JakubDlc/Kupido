# Design

## Context

Motivation siehe proposal.md. Ausgangslage:

- Vorlage `demo/kupido-demo.json`: `accounts[] {key, displayName, email}`, `categories[] {key, name}`, `listings[] {key, sellerKey, categoryKey, title, description, priceCents, location, condition, image}`. Zustände `like-new|very-good|good|fair`, ein Inserat mit `priceCents = 0`. `demo/kupido-demo.test.mjs` prüft diese Codes, die Vorlage bleibt daher unverändert.
- `User` (Id, Email, NormalizedEmail = `Trim().ToUpperInvariant()`, PasswordHash = BCrypt, Name), eindeutiger Index auf `NormalizedEmail`.
- `Listing`: `Category`, `Condition`, `Location` sind Freitext. Formular und Tests verwenden deutsche Zustände („Gut“, „Gebraucht“); der Filter vergleicht Kategorie und Zustand exakt (ILIKE ohne Platzhalter).
- `Program.cs` migriert beim Start, außer in `Testing` oder ohne Connection-String.
- Der Backend-Build-Kontext in Compose ist `./backend`; `demo/` liegt außerhalb.

## Goals / Non-Goals

**Goals:** Startseite nach `docker compose up` gefüllt; Import idempotent, ohne Schemaänderung; Passwort nur lokal.

**Non-Goals:** siehe proposal.md (Außerhalb des Scopes).

## Decisions

### Wiedererkennung über abgeleitete Ids (keine Migration)

- Id = deterministische GUID aus dem `key` (SHA-256 von `"kupido-demo:" + key`, erste 16 Byte, Version/Variant-Bits gesetzt). Gleicher Key → gleiche Id, auf jedem Rechner.
- **Konto:** existiert die Id, wird es übersprungen. Existiert die E-Mail schon unter einer anderen Id (z. B. jemand hat sich mit der Demo-Adresse registriert), wird das Konto ebenfalls nicht angelegt, und dessen Inserate verweisen auf das vorhandene Konto.
- **Inserat:** existiert die Id, wird es übersprungen; vorhandene Daten werden nie überschrieben.
- Alternative „neue Spalte `DemoKey`“ verworfen: bräuchte eine Migration für eine reine Entwicklungsfunktion.

### Abbildung

| Vorlage | Entity |
|---|---|
| `email` | `Email`, `NormalizedEmail` wie `AuthenticationService` |
| `displayName` | `Name` |
| Demo-Passwort | `PasswordHash = BCrypt.HashPassword(pw)` pro Konto |
| `priceCents` | `Price = priceCents / 100m` |
| `categoryKey` | `Category` = `name` der Kategorie |
| `condition` | `like-new` → „Wie neu“, `very-good` → „Sehr gut“, `good` → „Gut“, `fair` → „Gebraucht“ |
| `image: null` | `ImageUrls = []` |
| Reihenfolge | `CreatedAt` = Startzeit minus *i* Stunden, damit „Neueste zuerst“ der Vorlagenreihenfolge folgt |

### Ablauf und Schichten

- `DemoDataOptions` (Abschnitt `DemoData`): `Enabled` (bool), `Password` (string), `Path` (Default `demo/kupido-demo.json`, relativ zum Content-Root).
- `DemoDataSeeder` (`Services/DemoDataSeeder.cs`, scoped) mit `Task<DemoSeedResult> SeedIfEnabledAsync(CancellationToken)`. Prüfreihenfolge: Production → `Skipped`; nicht aktiviert → `Skipped`; Passwort fehlt oder < 8 Zeichen → Warnung, `Skipped`; Datei fehlt → Warnung, `Skipped`. Sonst Import und Info-Log „n Konten, m Inserate neu“. Das Ergebnis enthält die Zahl neu angelegter Konten und Inserate.
- Zugriff nur über `IUserRepository` und `IListingRepository` (vorhandene `FindByIdAsync`, `FindByNormalizedEmailAsync`, `GetByIdAsync`, `AddAsync`, `SaveChangesAsync`), am Ende ein `SaveChanges`.
- `Program.cs` ruft den Seeder im selben Scope direkt nach `MigrateAsync` auf, also nur mit echter relationaler DB und nicht in `Testing`. Tests rufen `SeedIfEnabledAsync` direkt auf.
- Passwort < 8 Zeichen wird abgelehnt, weil `POST /api/auth/login` kürzere Passwörter schon bei der Validierung mit 400 ablehnt; ein Demo-Login wäre unmöglich.

### docker-compose / .env

```yaml
backend:
  environment:
    DemoData__Enabled: "${KUPIDO_SEED_DEMO:-false}"
    DemoData__Password: "${KUPIDO_DEMO_PASSWORD:-}"
    DemoData__Path: "/app/demo/kupido-demo.json"
  volumes:
    - ./demo/kupido-demo.json:/app/demo/kupido-demo.json:ro
```

- Read-only-Bind-Mount statt Kopie ins Image: Der Build-Kontext `./backend` reicht nicht bis `demo/`, und eine Änderung des Build-Kontexts würde Dockerfile und CI betreffen.
- Ohne `.env` ist der Import aus (Default `false`), der CI-Smoke-Test ändert sich also nicht.
- `.env.example`: `KUPIDO_SEED_DEMO=true`, `KUPIDO_DEMO_PASSWORD=replace-with-a-local-demo-password` (Platzhalter, wie bei `JWT_KEY`).

### Tests

- Backend `DemoDataSeederTests` (Collection `Integration`, echte PostgreSQL über `KupidoApiFactory`, DB wird vor jedem Test geleert). Der Seeder wird mit eigenen Options und einer `IHostEnvironment`-Attrappe gebaut; Repositories kommen aus dem Scope der Factory. Pfad zur Vorlage: vom Testausgabeordner aufwärts bis `demo/kupido-demo.json`.
- Frontend: `home.spec.ts` prüft, dass eine Karte ohne `imageUrls` „Kein Foto verfügbar“ zeigt.

## Risks / Trade-offs

- [BCrypt für 10 Konten verlängert den ersten Start um ca. 1–2 s] → nur beim ersten Import; danach werden vorhandene Konten übersprungen, ohne zu hashen.
- [Demo-Passwort im Placeholder von `.env.example` wird unverändert übernommen] → ist nur ein lokales Demo-Passwort für fiktive `.invalid`-Adressen; die Doku empfiehlt ein eigenes.
- [Bind-Mount fehlt bei `dotnet run` ohne Compose] → `DemoData__Path` setzen; sonst Warnung und kein Import.
- [Abhängigkeit von #93] → Branch baut auf `feature/93-jwt-dev-fallback` auf, solange PR #94 offen ist.
