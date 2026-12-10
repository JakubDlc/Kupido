# AGENTS.md – Kupido

Regeln für alle KI-Agents (Claude Code, Freebuff, Codex …) und alle Menschen im Team.

## Projekt

Kupido ist ein Kleinanzeigen-Marktplatz nach dem Vorbild von willhaben (HTL-Schulprojekt, SYP, 5 Personen).
Benutzer stellen gebrauchte Artikel ein, suchen und filtern Inserate und kontaktieren Verkäufer per Nachricht.

MVP-Module: Auth & Profil, Inserate, Suche, Nachrichten, Favoriten.
Nicht im Scope: Bezahlung, Versand, Mobile App.

## Stack

- Frontend: Angular (Standalone Components), TypeScript
- Backend: ASP.NET Core Web API (C#, .NET 10), EF Core
- Datenbank: PostgreSQL
- Tests: xUnit (Backend), Angular-Tests (Frontend)
- Infrastruktur: docker-compose, GitHub Actions

## Ordnerstruktur

```
backend/Kupido.Api/      Web API (Controllers, Services, Repositories, DTOs, Entities)
backend/Kupido.Tests/    xUnit-Tests
frontend/                Angular-App
openspec/                Specs und Changes (OpenSpec)
.agents/skills/          Skills für alle Agents (Quelle)
.claude/skills/          Kopie für Claude Code
docker-compose.yml
```

## Befehle

```bash
docker compose up -d                  # DB (und später alles) starten
dotnet build backend
dotnet test backend
cd frontend && npm install && npm start
cd frontend && npm test -- --watch=false
```

Vor jedem Commit müssen Build und Tests grün sein.

## Workflow (verpflichtend)

Jede Änderung läuft so – keine Ausnahmen:

1. **Issue** mit REQ-ID existiert (Titel z. B. `REQ-INS-01 Inserat erstellen`)
2. **Branch** pro Issue: `feature/<issue>-<kurzname>`, `fix/<issue>-...`, `docs/<issue>-...`
3. **Spec** mit OpenSpec: Skill `openspec-propose-with-github`
4. **Umsetzung**: Skill `openspec-apply-with-github` – Tests zuerst, dann Code
5. **Pull Request** mit `Closes #<issue>`, Review durch eine zweite Person
6. **Archivieren** nach dem Merge: Skill `openspec-archive-with-github`

GitHub-Project: `Kupido`. Status: Todo → In Progress → In Review → Done.

### Verboten

- Direkt auf `main` committen oder pushen
- `git push --force`
- Pull Requests selbst mergen (das macht ein Mensch nach dem Review)
- Code ohne zugehörige Spec und REQ-ID schreiben
- Dateien in `openspec/specs/` direkt ändern – nur über einen Change in `openspec/changes/`
- Fremde Features ändern, ohne dass es im Issue steht
- Secrets, Passwörter oder `.env`-Dateien committen

## Nachvollziehbarkeit (REQ-IDs)

Jede Anforderung hat eine ID: `REQ-<MODUL>-<Nr>`, z. B. `REQ-INS-01`.
Module: `AUTH`, `USR`, `INS`, `SRCH`, `MSG`, `FAV`, `UI`, `NF`, `ADM` (Admin, Moderation).

Die ID muss vorkommen in: Issue-Titel, Spec (`### Requirement: ... (REQ-INS-01)`), Test und PR-Beschreibung.

Jedes Scenario der Spec bekommt mindestens einen Test:

```csharp
[Fact, Trait("Req", "REQ-INS-01")]
public async Task CreateListing_MissingPrice_Returns400() { ... }
```

## Konventionen

### Backend (C#)

- Schichten: Controller → Service → Repository. Controller enthalten keine Logik und greifen nie direkt auf den DbContext zu.
- Nach außen nur DTOs, nie Entities zurückgeben.
- Durchgehend `async`/`await`.
- Fehler als `ProblemDetails` (400 Validierung, 401 nicht eingeloggt, 403 fremde Ressource, 404 nicht gefunden).
- Listen-Endpunkte mit Paging: `?page=1&pageSize=20`.
- Namen: PascalCase für Klassen und Methoden, Interfaces mit `I`-Präfix.

### Frontend (Angular)

- Standalone Components, ein Feature pro Ordner unter `src/app/features/<feature>/`.
- API-Aufrufe nur über Services, nie direkt in Components.
- Das Frontend greift nie direkt auf die Datenbank zu (REQ-NF-01).
- Fehler der API werden als verständliche Meldung angezeigt (REQ-UI-02).

### Commits

Conventional Commits mit Issue-Nummer:

```
feat(inserate): Inserat erstellen (#12)
fix(auth): Login bei falschem Passwort (#7)
docs(spec): Inserat erstellen vorschlagen (#12)
test(suche): Filter nach Preis (#15)
```

## KI-Transparenz

- Commits, die ein Agent schreibt, enden mit einer `Co-Authored-By`-Zeile des Agents.
- Im PR steht unter „KI-Einsatz“, welches Tool verwendet wurde, was die KI gemacht hat und was selbst geprüft oder geändert wurde.
- Ein Agent erfindet keine Anforderungen. Ist etwas unklar, fragt er nach, statt zu raten.

## Skills pflegen

Skills werden nur in `.agents/skills/` geändert und danach nach `.claude/skills/` kopiert, damit beide Ordner gleich bleiben.
