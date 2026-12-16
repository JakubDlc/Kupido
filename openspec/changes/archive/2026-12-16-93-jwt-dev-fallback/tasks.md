# Tasks

## 1. Tests zuerst (REQ-AUTH-02, REQ-NF-02)

- [x] 1.1 `backend/Kupido.Tests/JwtKeyConfigurationTests.cs` mit eigener Factory (Umgebung wählbar, `Jwt:Key` leer, In-Memory-Datenbank) anlegen
- [x] 1.2 Test „Login ohne Schlüssel in Development → 200 mit Token“ (`Trait Req REQ-AUTH-02`) und „Token aus diesem Login wird von `GET /api/auth/me` akzeptiert“ (`Trait Req REQ-NF-02`) schreiben
- [x] 1.3 Test „Start in Production ohne Schlüssel scheitert mit Meldung, die `Jwt__Key` nennt“ (`Trait Req REQ-NF-02`) schreiben und prüfen, dass alle drei rot sind

## 2. Umsetzung

- [x] 2.1 `JwtSigningKey.Resolve` in `Options/JwtSigningKey.cs` umsetzen, `JwtOptions.Key` setzbar machen
- [x] 2.2 `Program.cs`: Schlüssel einmal bestimmen, für Prüfen und (per `PostConfigure`) für Ausstellen verwenden, Warnung bei Ersatzschlüssel loggen
- [x] 2.3 `dotnet build backend` und `dotnet test backend` grün

## 3. Doku und Abschluss

- [x] 3.1 `docs/development-setup.md`: Verhalten mit und ohne `JWT_KEY` beschreiben
- [x] 3.2 Manuell: `docker compose up --build` ohne `.env` (eigener Projektname, `--env-file /dev/null`) → Registrieren 201, Login 200, `/api/auth/me` mit dem Token 200 über den Frontend-Port; mit `KUPIDO_ENVIRONMENT=Production` startet das Backend nicht und loggt die Meldung zu `Jwt__Key`
