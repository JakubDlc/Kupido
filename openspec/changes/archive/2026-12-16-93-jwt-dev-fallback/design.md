# Design

## Context

Motivation siehe proposal.md. Ausgangslage im Code:

- `Program.cs` liest `Jwt` in eine lokale `JwtOptions`-Instanz. Ist `Key` leer, erzeugt es für `TokenValidationParameters` einen **zufälligen** Schlüssel (32 Byte, Base64).
- `JwtTokenService` liest `IOptions<JwtOptions>` direkt aus der Konfiguration. Ist `Key` leer, wirft es `MissingJwtKeyException`; `AuthController.Login` macht daraus HTTP 500.
- `JwtOptions.Key` ist `init`-only.
- Die Testfactories (`KupidoApiFactory`, `AuthApiFactory`) setzen immer einen festen `Jwt:Key` und laufen in der Umgebung `Testing`.

## Goals / Non-Goals

**Goals:**
- Genau **eine** Stelle entscheidet beim Start, welcher Schlüssel gilt. Ausstellen und Prüfen nutzen danach denselben Wert.
- Production ohne Schlüssel scheitert sofort beim Start (fail fast), nicht erst beim ersten Login.

**Non-Goals:**
- Kein fester Entwicklungsschlüssel im Repo, keine Prüfung der Schlüssellänge (siehe proposal.md).

## Decisions

- **Neue Klasse `JwtSigningKey` (`Options/JwtSigningKey.cs`)** mit `static string Resolve(string? configuredKey, IHostEnvironment environment, out bool usedFallback)`:
  - Schlüssel gesetzt → unverändert zurück.
  - Kein Schlüssel und `environment.IsProduction()` → `InvalidOperationException` mit Text „Jwt:Key ist nicht gesetzt. In Production startet Kupido nur mit einem JWT-Schlüssel: Umgebungsvariable Jwt__Key (docker compose: JWT_KEY in .env) setzen.“
  - Sonst → zufälliger Schlüssel (32 Byte, Base64, wie bisher) und `usedFallback = true`.
- **`Program.cs`** ruft `Resolve` einmal auf, nutzt den Wert für `TokenValidationParameters` und setzt ihn per `PostConfigure<JwtOptions>` auch für `JwtTokenService`. Dafür wird `JwtOptions.Key` von `init` auf `set` geändert. Nach `Build()` schreibt `app.Logger` bei `usedFallback` eine Warnung („kein Jwt:Key gesetzt, zufälliger Entwicklungsschlüssel; Tokens gelten nur bis zum Neustart“).
- **Warum zufällig statt fester Entwicklungsschlüssel im Code:** Ein fester, öffentlich bekannter Schlüssel würde jedem erlauben, Tokens zu fälschen, falls jemand versehentlich mit `KUPIDO_ENVIRONMENT=Development` öffentlich startet. Der Preis: Nach einem Neustart des Backends sind alte Tokens ungültig, man muss sich neu anmelden. Für Entwicklung und Demo ist das vertretbar. Wer stabile Tokens will, setzt `JWT_KEY` in `.env`.
- **Warum „alles außer Production“ statt „nur Development“:** Die Anforderung verlangt ausdrücklich nur, dass Production ohne Schlüssel nicht startet. `Testing` und eine mögliche Demo-Umgebung sollen sich wie Development verhalten.
- **`MissingJwtKeyException` bleibt** in `JwtTokenService` und `AuthController` als Absicherung, wird im normalen Betrieb aber nicht mehr erreicht.

### Tests

- Eigene `WebApplicationFactory<Program>` in `JwtKeyConfigurationTests.cs` mit Umgebung als Parameter, `Jwt:Key` leer und In-Memory-Datenbank (wie `AuthApiFactory`).
- Development ohne Schlüssel: registrieren, `POST /api/auth/login` → 200 mit Token, `GET /api/auth/me` mit diesem Token → 200.
- Production ohne Schlüssel: Zugriff auf `factory.Server` wirft; die Meldung enthält `Jwt__Key`.

### docker-compose

Keine Änderung. `Jwt__Key: "${JWT_KEY:-}"` bleibt; ohne `.env` greift in Development der Ersatzschlüssel, mit `KUPIDO_ENVIRONMENT=Production` und ohne `JWT_KEY` startet das Backend nicht und Compose meldet den Container als fehlerhaft.

## Risks / Trade-offs

- [Tokens nach Backend-Neustart ungültig] → Frontend bekommt 401 und der Benutzer meldet sich neu an; mit `JWT_KEY` in `.env` vermeidbar. Steht in `docs/development-setup.md`.
- [Jemand betreibt die API öffentlich als Development] → zufälliger Schlüssel ist nicht vorhersagbar; Warnung im Log.
