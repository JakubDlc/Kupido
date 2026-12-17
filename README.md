# Kupido

Kupido ist ein Online-Kleinanzeigen-Marktplatz nach dem Vorbild von willhaben.
Registrierte Benutzer stellen gebrauchte Artikel als Anzeigen ein. Andere Benutzer suchen und filtern Anzeigen und kontaktieren den Verkäufer direkt.

Zahlung, Versand und Käuferschutz gehören nicht zum Umfang. Käufer und Verkäufer regeln das selbst.

Schulprojekt im Fach SYP (4AHINF), umgesetzt von einem 5er-Team mit einem agentischen, spec-getriebenen Workflow (OpenSpec + Claude Code + Codex + Freebuff).

## Tech-Stack

| Bereich     | Technologie                                   |
|-------------|-----------------------------------------------|
| Frontend    | Angular (TypeScript)                          |
| Backend     | ASP.NET Core Web API (C#), REST/JSON          |
| Datenbank   | PostgreSQL mit Entity Framework Core (Code-First, Migrations) |
| Tests       | xUnit (Backend), Angular-Tests (Frontend)     |
| Betrieb     | docker-compose                                |

## Starten

Diese Anleitung ist für alle, die das Projekt zum ersten Mal öffnen.

**Voraussetzung:** Docker mit Compose-Plugin (`docker compose version` muss funktionieren). Alle Befehle im Repository-Stamm ausführen.

Frontend, Backend und PostgreSQL starten gemeinsam. Danach ist Kupido erreichbar unter:

| Was | Adresse |
|---|---|
| Kupido (Frontend und API) | **http://127.0.0.1:8080** |
| Technischer Status der API | **http://127.0.0.1:8080/api/health** (antwortet mit `Healthy`) |

### Variante A: Mit Demo-Daten (empfohlen für die Präsentation)

1. Konfiguration anlegen:

   ```bash
   cp .env.example .env
   ```

2. In der `.env` bei `KUPIDO_DEMO_PASSWORD` ein eigenes Passwort mit mindestens 8 Zeichen eintragen. `KUPIDO_SEED_DEMO=true` steht schon drin.

   ```bash
   KUPIDO_SEED_DEMO=true
   KUPIDO_DEMO_PASSWORD=<eigenes-Passwort-mindestens-8-Zeichen>
   ```

   Die `.env` ist von Git ignoriert, das Passwort landet nie im Repository. Ist das Passwort leer oder kürzer als 8 Zeichen, importiert das Backend nichts und schreibt eine Warnung ins Log.

3. Starten:

   ```bash
   docker compose up --build
   ```

Was man danach sieht: Das Backend spielt die Vorlage [`demo/kupido-demo.json`](demo/kupido-demo.json) ein, also **10 Demo-Konten, 7 Kategorien und 42 Inserate**. Im Backend-Log steht `Demo-Daten importiert: 10 Konten und 42 Inserate neu angelegt.` Bei jedem weiteren Start wird nichts doppelt angelegt. Die Inserate haben keine Fotos, das Frontend zeigt einen Platzhalter.

Login unter **http://127.0.0.1:8080/login** mit einem der Konten

- `kupido-demo-01@example.invalid`
- …
- `kupido-demo-10@example.invalid`

und dem Passwort aus `KUPIDO_DEMO_PASSWORD` in der `.env` (gleich für alle zehn Konten). Mit zwei Konten in zwei Browserfenstern lassen sich Merkliste und Nachrichten zeigen. Details: [docs/demo-data.md](docs/demo-data.md).

### Variante B: Ohne Demo-Daten

Entweder in der `.env` setzen:

```bash
KUPIDO_SEED_DEMO=false
```

oder ganz ohne `.env` starten (dann ist der Import standardmäßig aus):

```bash
docker compose up --build
```

Auch ohne `.env` funktionieren Registrierung und Login (seit #93/#94). Das Backend erzeugt dann einen zufälligen JWT-Schlüssel, nach einem Neustart muss man sich neu anmelden. Unter **http://127.0.0.1:8080** ein eigenes Konto registrieren und loslegen.

### Neu anfangen / Daten löschen

```bash
docker compose down -v
```

Das löscht Container **und** die Volumes `postgres-data` (Datenbank) und `kupido-images` (hochgeladene Bilder).

> **Wichtig:** Einmal importierte Demo-Daten bleiben in der Datenbank, auch wenn man danach `KUPIDO_SEED_DEMO=false` setzt. Wer von Variante A auf B wechseln will, muss vorher `docker compose down -v` ausführen.

Auch Bild-Uploads liegen im Volume `kupido-images`. Sie überleben `docker compose down` und Neustarts, werden aber mit `docker compose down -v` ebenfalls gelöscht.

### Stoppen

- Im Terminal mit `docker compose up`: **Strg+C**. Die Container halten an, die Daten bleiben.
- `docker compose down` entfernt Container und Netzwerk. Datenbank und Bilder bleiben erhalten.

Konfiguration, Smoke-Test und Arbeiten ohne Docker: [docs/development-setup.md](docs/development-setup.md).

## Module

| Kürzel | Inhalt                                                       |
|--------|--------------------------------------------------------------|
| `AUTH` | Registrierung, Login, Session                                |
| `USR`  | Profil, Konto                                                |
| `INS`  | Inserate erstellen, bearbeiten, löschen; Bilder, Kategorien  |
| `SRCH` | Suche, Filter, Sortierung                                    |
| `MSG`  | Nachrichten an den Verkäufer                                 |
| `FAV`  | Favoriten, Merkliste                                         |
| `UI`   | Oberfläche, gemeinsame Komponenten, Fehlermeldungen          |
| `NF`   | Nichtfunktionale Anforderungen                               |
| `ADM`  | Admin, Moderation                                            |

## Spec-getriebener Workflow

Die Specs unter `openspec/specs/` sind die Quelle der Wahrheit. Code folgt den Specs, nicht umgekehrt.
Projektkontext und Regeln für die Agenten stehen in [`openspec/config.yaml`](openspec/config.yaml).

Ablauf pro Feature:

1. **Issue anlegen** auf GitHub.
2. **Branch erstellen** für genau dieses Issue.
3. **Change vorschlagen:** `/openspec-propose`. Es entstehen proposal, design, specs und tasks unter `openspec/changes/<name>/`. Der Change-Name entspricht dem Branch-Namen ohne Präfix.
4. **Umsetzen:** `/openspec-apply-change` arbeitet die Tasks ab.
5. **PR gegen `main`** mit `Closes #<Issue>` und den betroffenen REQ-IDs.
6. **Archivieren** im selben PR, vor dem Merge: `/openspec-archive-change`. Die Delta-Specs werden in `openspec/specs/` übernommen und der Change landet unter `openspec/changes/archive/`. So machen wir es seit #19.

Grundregel: **1 Issue = 1 Branch = 1 PR = 1 OpenSpec-Change.**

### Anforderungs-IDs

Jede Anforderung hat eine stabile ID im Format `REQ-<MODUL>-<Nr>`, z. B. `REQ-AUTH-001`.
IDs werden nie umnummeriert oder wiederverwendet. Neue Anforderungen bekommen die nächste freie Nummer im Modul.

In den Specs:

```markdown
### Requirement: REQ-LISTING-003 Anzeige bearbeiten
Der Verkäufer SHALL eigene Anzeigen bearbeiten können.

#### Scenario: Preis ändern
- **WHEN** der Verkäufer den Preis seiner Anzeige ändert
- **THEN** zeigt die Anzeige den neuen Preis
```

### Tests und Rückverfolgbarkeit

Jede Anforderung ist durch mindestens einen automatisierten Test abgedeckt.

Backend (xUnit):

```csharp
[Fact]
[Trait("Req", "REQ-AUTH-001")]
public async Task Register_WithValidData_CreatesUser() { ... }
```

Tests für eine Anforderung gezielt ausführen:

```bash
dotnet test --filter "Req=REQ-AUTH-001"
```

Testdatenbank, Test-User-Helper und Beispiele für Integrationstests: [docs/testing.md](docs/testing.md). Die Backend-Tests brauchen Docker.

Frontend (Angular): die ID steht im Testtitel, z. B. `it('REQ-SEARCH-002: filtert nach Kategorie', ...)`.

## Konventionen

- OpenSpec-Artefakte (proposal, design, specs, tasks) auf **Deutsch**.
- Code, Bezeichner, API-Routen, Commit-Messages und Branch-Namen auf **Englisch**.
- Schemaänderungen nur über EF-Core-Migrations.

## Projektstruktur

```
openspec/
  config.yaml      Projektkontext und Regeln für die Agenten
  specs/           aktuelle Specs (Quelle der Wahrheit)
  changes/         offene Changes; archive/ für abgeschlossene
.claude/skills/    OpenSpec-Skills für Claude Code
.agents/skills/    OpenSpec-Skills für andere Agenten
```
