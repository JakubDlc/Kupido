# Proposal

## Why

Issue #93 (AP 3.1). `docker-compose.yml` setzt `Jwt__Key` auf `${JWT_KEY:-}`. Ohne `.env` ist der Schlüssel also leer. `Program.cs` nimmt für die **Prüfung** von Tokens dann einen zufälligen Ersatzschlüssel, `JwtTokenService` beim **Ausstellen** aber nicht: Er wirft `MissingJwtKeyException`, und `POST /api/auth/login` antwortet mit HTTP 500. Wer das Projekt frisch klont und `docker compose up` startet, kann sich nicht anmelden. Das blockiert auch die Demo-Daten (#90). In Production dagegen startet die API heute ohne Schlüssel scheinbar normal und fällt erst beim ersten Login auf.

## What Changes

- **Development (und jede andere Umgebung außer Production):** Ist kein `Jwt:Key` gesetzt, verwendet die API **einen** Ersatzschlüssel für Ausstellen **und** Prüfen. Der Login liefert HTTP 200, das Token wird von geschützten Endpunkten akzeptiert. Beim Start steht eine Warnung im Log.
- **Production:** Ohne `Jwt:Key` bricht die API den Start ab, mit einer klaren Fehlermeldung, die `Jwt__Key` bzw. `JWT_KEY` nennt. Es wird nie ein Ersatzschlüssel verwendet.
- Ein gesetzter Schlüssel wird wie bisher unverändert verwendet.
- `docs/development-setup.md`: kurzer Hinweis zum Verhalten mit und ohne `JWT_KEY`.

Betroffene REQ-IDs: **REQ-AUTH-02** (Login, neues Szenario), **REQ-NF-02** (Sicherheit der Authentifizierung, neue Szenarien). Keine neuen IDs.

## Capabilities

### New Capabilities

### Modified Capabilities
- `user-auth`: REQ-AUTH-02 bekommt das Szenario „Login ohne konfigurierten Schlüssel in Development“, REQ-NF-02 die Szenarien „Gleicher Schlüssel für Ausstellen und Prüfen“ und „Start in Production ohne Schlüssel“.

## Impact

- Backend: `Program.cs` (Schlüssel einmal beim Start bestimmen), neue kleine Klasse für die Schlüsselauswahl unter `Options/`, `JwtOptions` (Key nachträglich setzbar). `JwtTokenService` und `AuthController` bleiben unverändert (die `MissingJwtKeyException` bleibt als Absicherung).
- Tests: neue Tests in `backend/Kupido.Tests/JwtKeyConfigurationTests.cs`.
- Keine Migration, keine Frontend-Änderung, `docker-compose.yml` und `.env.example` bleiben gleich.

## Außerhalb des Scopes

- Mindestlänge oder Stärke eines **gesetzten** Schlüssels prüfen.
- Schlüsselrotation, Refresh-Tokens, Ablaufzeit.
- Über Neustarts gleichbleibender Ersatzschlüssel (Tokens aus Development werden nach einem Neustart ungültig, siehe design.md).
