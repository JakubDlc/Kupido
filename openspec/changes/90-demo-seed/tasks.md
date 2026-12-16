# Tasks

## 1. Tests zuerst (REQ-NF-04)

- [ ] 1.1 `backend/Kupido.Tests/DemoDataSeederTests.cs` (Collection `Integration`) mit `[Trait("Req", "REQ-NF-04")]`: Import bei leerer DB (10 Konten, 42 Inserate, Verkäufer, Preis, Kategorie, leere Bilder), Zustandsabbildung, zweiter Import, Production, nicht aktiviert, fehlendes Passwort, Login als Demo-User
- [ ] 1.2 Frontend-Test in `features/home/home.spec.ts`: `it('REQ-NF-04: …')` Karte ohne Bild zeigt „Kein Foto verfügbar“
- [ ] 1.3 Prüfen, dass die Backend-Tests rot sind (Build-Fehler bzw. fehlgeschlagene Assertions)

## 2. Umsetzung Backend

- [ ] 2.1 `DemoDataOptions` und `DemoDataSeeder` (Vorlage lesen, Ids aus Keys ableiten, Konten und Inserate anlegen, Logs) umsetzen
- [ ] 2.2 Registrierung und Aufruf nach `MigrateAsync` in `Program.cs`
- [ ] 2.3 `dotnet build backend`, `dotnet test backend`, `npm test -- --watch=false`, `node --test demo/kupido-demo.test.mjs` grün

## 3. Konfiguration und Doku

- [ ] 3.1 `docker-compose.yml` (Variablen, Read-only-Mount) und `.env.example` (Aktivierung, Passwort-Platzhalter)
- [ ] 3.2 `docs/demo-data.md`: Import einschalten, als Demo-User einloggen, Ist-Stand statt Planung
- [ ] 3.3 `docs/traceability.md`: REQ-NF-04 um #90 und die neuen Tests ergänzen

## 4. Abnahme

- [ ] 4.1 `docker compose down -v && docker compose up --build` mit `KUPIDO_SEED_DEMO=true` und Demo-Passwort in `.env`: Startseite zeigt Inserate, Suche und Filter funktionieren, Login als Demo-User klappt
- [ ] 4.2 Zweiter Start (`docker compose restart backend`): keine doppelten Inserate
