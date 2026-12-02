# Tasks

## 1. Testprojekt und Testdatenbank

- [ ] 1.1 `backend/Kupido.Tests` anlegen bzw. aus #6 übernehmen, Pakete `Testcontainers.PostgreSql` und `Respawn` hinzufügen; `dotnet build backend` ist grün
- [ ] 1.2 Tests mit `[Trait("Req", "REQ-NF-03")]` schreiben: eigene Datenbank mit Migrations, keine Daten im Compose-Postgres, Daten eines Tests im nächsten Test nicht sichtbar; Tests schlagen zunächst fehl
- [ ] 1.3 `KupidoApiFactory` mit Testcontainers, Migrations und Respawn-Reset in der Collection `Integration` umsetzen; Tests aus 1.2 sind grün

## 2. Test-User-Helper

- [ ] 2.1 Tests mit `[Trait("Req", "REQ-NF-03")]` schreiben: angemeldeter Client → nicht 401, anonymer Client → 401, Benutzer A und B unterscheidbar über `GET /api/test/whoami`
- [ ] 2.2 `TestAuthHandler`, `CreateClientAsUser`, `CreateAnonymousClient`, `CreateTestUserAsync` und den Test-Endpunkt umsetzen; Tests aus 2.1 sind grün

## 3. Doku und Nachverfolgbarkeit

- [ ] 3.1 `docs/testing.md` schreiben (Voraussetzung Docker, Beispieltest mit Test-User, Trait-Konvention, Filter `--filter "Req=REQ-NF-03"`); das Beispiel kompiliert als echter Test
- [ ] 3.2 Prüfen, dass `dotnet test backend --filter "Req=REQ-NF-03"` genau die Tests dieser Change ausführt

## 4. Abschluss

- [ ] 4.1 `docker compose up` startet weiterhin, `dotnet build backend` und `dotnet test backend` sind grün
