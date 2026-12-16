# Proposal

## Why

Issue #90 (AP 8.3). Die Vorlage `demo/kupido-demo.json` (10 fiktive Konten, 7 Kategorien, 42 Inserate, seit #8) wird nie in die Datenbank geladen. Wer `docker compose up` startet, sieht eine leere Startseite und muss für die Endpräsentation erst selbst Konten und Inserate anlegen. Die Fachmodelle (User #12, Listing mit `SellerId` #38/#55) sind inzwischen fertig, der geplante Ablauf steht in `docs/demo-data.md`. Der Login ohne `.env` funktioniert seit #93 (PR #94).

## What Changes

- **Automatischer Import beim Start (REQ-NF-04):** Nach den Migrationen spielt das Backend die Vorlage ein, aber nur, wenn `KUPIDO_SEED_DEMO=true` gesetzt ist und die Umgebung **nicht** Production ist. In Production wird nie importiert.
- **Idempotent:** Konten und Inserate werden über ihre stabilen `key`-Werte wiedererkannt. Ein zweiter Start legt nichts doppelt an und überschreibt keine Änderungen.
- **Konten:** E-Mail und Anzeigename aus der Vorlage, Passwort als BCrypt-Hash wie bei der Registrierung. Das gemeinsame Demo-Passwort kommt aus `KUPIDO_DEMO_PASSWORD` (lokale `.env`), nie aus dem Repo. Fehlt es, wird nicht importiert, und eine Warnung erscheint im Log.
- **Inserate:** richtiger Verkäufer, Preis = `priceCents / 100` Euro, Kategorie = Kategoriename der Vorlage, Zustand als deutscher Text wie im Backend und Formular üblich, leere Bildliste (Frontend zeigt den Platzhalter „Kein Foto verfügbar“).
- `docker-compose.yml`: neue Variablen `KUPIDO_SEED_DEMO` (Default `false`) und `KUPIDO_DEMO_PASSWORD`; die Vorlage wird schreibgeschützt in den Backend-Container eingebunden.
- `.env.example`: `KUPIDO_SEED_DEMO=true` und Platzhalter für `KUPIDO_DEMO_PASSWORD`.
- `docs/demo-data.md`: Import einschalten, als Demo-User einloggen; Abschnitt „Integration …“ wird zum Ist-Stand.

Betroffene REQ-IDs: **REQ-NF-04** (neue Anforderung „Automatischer Import der Demo-Daten“ in `demo-fixtures`). Die Vorlage und ihre Tests bleiben unverändert.

## Capabilities

### New Capabilities

### Modified Capabilities
- `demo-fixtures`: neue Anforderung REQ-NF-04 „Automatischer Import der Demo-Daten“ mit Szenarien für Import, Wiederholung, Production, fehlende Aktivierung, fehlendes Passwort, Demo-Login und Bild-Platzhalter.

## Impact

- Backend: neuer `DemoDataSeeder` (Service, nutzt `IUserRepository`/`IListingRepository`), `DemoDataOptions`, Aufruf in `Program.cs` nach `MigrateAsync`. Keine neue Entität, **keine Migration**.
- Tests: `backend/Kupido.Tests/DemoDataSeederTests.cs` (Testcontainers-PostgreSQL über `KupidoApiFactory`), ein Frontend-Test in `features/home/home.spec.ts` für den Platzhalter. Eingriff in `home.spec.ts` ist nur ein zusätzlicher Test.
- `docker-compose.yml`, `.env.example`, `docs/demo-data.md`, `docs/traceability.md`.
- Baut auf #93 auf (Branch `feature/93-jwt-dev-fallback`), solange PR #94 nicht gemerged ist.

## Außerhalb des Scopes

- Eigene Fotos für die Demo-Inserate (Bildfeld bleibt leer).
- Demo-Favoriten oder Demo-Nachrichten.
- Löschen oder Zurücksetzen von Demo-Daten (dafür `docker compose down -v`).
- Feste Auswahllisten für Kategorie und Zustand im Backend.
