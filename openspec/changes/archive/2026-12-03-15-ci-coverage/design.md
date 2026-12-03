# Design

## Context

PR #51 (Issue #7) hat `.github/workflows/ci.yml` eingeführt. Der Job `Backend build and tests` führt die Tests mit `--collect "XPlat Code Coverage"` aus, prüft mit `scripts/service_coverage.py` die 70-%-Grenze für die fachlichen Services, schreibt das Ergebnis in die Job-Zusammenfassung und lädt TRX und Cobertura als Artefakt `backend-test-results` hoch (`if: always()`). Die Doku dazu steht in `docs/ci.md`.

Ursprünglich war ein eigener Workflow `backend-coverage.yml` geplant. Er entfällt, weil #7 zuerst fertig war.

## Goals / Non-Goals

**Goals:**
- Coverage pro PR sichtbar, ohne lokale Werkzeuge.
- Schwelle nur für die Service-Schicht, wie in AP 8.1b vorgegeben.
- Nur ergänzen, was #7 nicht liefert: HTML-Bericht, Nachweis für fehlschlagende Tests, Doku in `docs/testing.md`.

**Non-Goals:**
- Kein zweiter Workflow, keine zweite Schwellen-Prüfung.
- Kein externer Dienst (Codecov o. Ä.), keine Badges, keine Bot-Kommentare im PR.

## Decisions

### Bestehenden Job erweitern
Der HTML-Bericht entsteht als zusätzlicher Schritt im Job `Backend build and tests`, zwischen Schwellen-Prüfung und Upload. Er landet in `coverage-report/` im Ergebnisordner und damit im bestehenden Artefakt `backend-test-results`.
- Alternative: eigenes Artefakt `coverage-report`. Verworfen, damit es nur ein Artefakt pro Lauf gibt.

### ReportGenerator als lokal installiertes Tool
`dotnet-reportgenerator-globaltool` in fester Version (5.6.1) per `--tool-path` nach `$RUNNER_TEMP/tools`, Berichtstyp `HtmlInline`, Migrations per `-filefilters` ausgeblendet. Der Schritt läuft mit `if: ${{ !cancelled() }}`, also auch nach fehlgeschlagenen Tests. Ohne Cobertura-Datei überspringt er sich; dann schlägt ohnehin schon die Schwellen-Prüfung fehl.

### Schwelle bleibt bei `scripts/service_coverage.py`
Gemessen werden die Implementierungen unter `backend/Kupido.Api/Services/` ohne Interfaces und ohne `JwtTokenService.cs` (siehe `docs/ci.md`). Der HTML-Bericht zeigt alle Schichten und ist nur informativ.

## API / Datenbank / Compose

Keine Endpunkte, keine Entitäten, keine Migrations, keine Änderung an `docker-compose.yml`.

## Risks / Trade-offs

- [Tool-Installation verlängert den Job um einige Sekunden] → Akzeptiert.
- [Nachweis „fehlschlagender Test“ braucht einen roten Lauf] → Ein absichtlich fehlschlagender Test wird im PR gepusht und per Revert-Commit wieder entfernt; beide Lauf-Links stehen im PR.
