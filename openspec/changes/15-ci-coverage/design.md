# Design

## Context

Auf `main` gibt es noch kein Backend und keine CI außer `copilot-setup-steps.yml`. Das Testprojekt kommt aus #6/#13 und nutzt bereits `coverlet.collector`. Integrationstests brauchen Docker (Testcontainers), das auf `ubuntu-latest`-Runnern vorhanden ist.

## Goals / Non-Goals

**Goals:**
- Coverage pro PR sichtbar, ohne lokale Werkzeuge.
- Schwelle nur für die Service-Schicht, wie in AP 8.1b vorgegeben.

**Non-Goals:**
- Kein externer Dienst (Codecov o. Ä.), keine Badges.
- Keine Bot-Kommentare im PR (würden Schreibrechte für Workflows aus Forks brauchen).

## Decisions

### Eigener Workflow `backend-coverage.yml`
Trigger `pull_request` auf `main` und `workflow_dispatch`. Schritte: Checkout → `actions/setup-dotnet` (10.0.x) → `dotnet test backend --collect:"XPlat Code Coverage" --results-directory coverage` → ReportGenerator (`HtmlInline;MarkdownSummaryGithub;Cobertura`) → Markdown an `$GITHUB_STEP_SUMMARY` → `actions/upload-artifact` mit Namen `coverage-report` (`if: always()`) → Schwellen-Prüfung.
- Alternative: Job in die CI aus #7 einbauen. Verworfen, damit sich die Changes nicht gegenseitig blockieren. Nach dem Merge von #7 kann man zusammenführen.

### Schwelle nur für `Kupido.Api.Services`
ReportGenerator erzeugt mit `-classfilters:+Kupido.Api.Services.*` einen zweiten Cobertura-Bericht nur für die Services. Ein kurzer Shell-Schritt liest `line-rate` und bricht unter 0,70 mit Exit-Code 1 ab. Gibt es noch keine Service-Klassen, meldet der Schritt „keine Service-Klassen“ und ist erfolgreich, damit frühe PRs nicht blockiert werden.
- Alternative: `coverlet.msbuild` mit `/p:Threshold`. Verworfen, weil das die Gesamtabdeckung aller Assemblies misst und nicht nur die Service-Schicht.

### Gesamtabdeckung nur informativ
Der HTML-Bericht zeigt alle Schichten, die Schwelle gilt nur für Services.

## API / Datenbank / Compose

Keine Endpunkte, keine Entitäten, keine Migrations, keine Änderung an `docker-compose.yml`.

## Risks / Trade-offs

- [Service-Namespace weicht ab] → Konvention aus AGENTS.md (Controller → Service → Repository); Filter steht zentral im Workflow und ist leicht anpassbar.
- [Integrationstests in CI langsam] → Akzeptiert; NuGet-Cache über `actions/setup-dotnet`.
- [Check ist ohne Branch-Protection nicht verpflichtend] → Eintrag als Pflicht-Check über #7.
