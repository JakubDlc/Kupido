# Proposal

## Why

Issue #15 (AP 8.1b). REQ-NF-03 verlangt, dass Anforderungen durch automatisierte Tests abgedeckt sind. Ohne Coverage-Messung in der CI sieht im Review niemand, ob die Service-Schicht ausreichend getestet ist.

## What Changes

Seit PR #51 (#7) misst `.github/workflows/ci.yml` die Coverage bereits, prüft die 70-%-Grenze und lädt TRX und Cobertura als Artefakt `backend-test-results` hoch. Diese Change hält das als Spec fest und ergänzt:

- HTML-Coverage-Bericht (ReportGenerator) im bestehenden Artefakt `backend-test-results`, Ordner `coverage-report/`.
- Nachweis im PR, dass ein fehlschlagender Test den Check rot macht und das Artefakt trotzdem hochgeladen wird.
- Abschnitt „Coverage in CI“ in `docs/testing.md` mit Verweis auf `docs/ci.md`.

Betroffene REQ-IDs: REQ-NF-03 (Teil „Coverage in CI“). Die Testinfrastruktur kommt aus AP 8.1a (#13).

## Capabilities

### New Capabilities

### Modified Capabilities
- `test-infrastructure`: zwei neue Requirements für Coverage-Bericht und Mindestabdeckung der Service-Schicht.

## Impact

- Ein zusätzlicher Schritt im Job `Backend build and tests` von `.github/workflows/ci.yml`; kein neuer Workflow.
- Tool `dotnet-reportgenerator-globaltool` nur in der CI.
- `docs/testing.md`.

## Außerhalb des Scopes

- Frontend-Coverage.
- Branch-Protection-Regeln (Issue #7, `docs/ci.md`).
- Coverage-Ziele für Controller und Repositories.
