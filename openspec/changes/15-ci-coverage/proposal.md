# Proposal

## Why

Issue #15 (AP 8.1b). REQ-NF-03 verlangt, dass Anforderungen durch automatisierte Tests abgedeckt sind. Ohne Coverage-Messung in der CI sieht im Review niemand, ob die Service-Schicht ausreichend getestet ist.

## What Changes

- GitHub-Actions-Workflow, der bei jedem Pull Request gegen `main` die Backend-Tests mit Coverage-Messung ausführt.
- Coverage-Bericht (HTML und Zusammenfassung) als Artefakt am Workflow-Lauf des PRs; die Zusammenfassung erscheint zusätzlich in der Job-Übersicht.
- Ziel: mindestens 70 % Zeilenabdeckung der Service-Schicht (`Kupido.Api.Services`). Liegt der Wert darunter, schlägt der Check fehl.

Betroffene REQ-IDs: REQ-NF-03 (neu, Teil „Coverage in CI“). Die Testinfrastruktur kommt aus AP 8.1a (#13).

## Capabilities

### New Capabilities
- `test-infrastructure`: Ergänzt um die Coverage-Messung in der CI. Die Capability wird von #13 eingeführt; wird #13 zuerst archiviert, ist diese Delta-Spec eine Ergänzung der bestehenden Capability.

### Modified Capabilities

## Impact

- Neuer Workflow `.github/workflows/backend-coverage.yml`.
- Test-Abhängigkeit `coverlet.collector` (in #6 bereits vorhanden), Tool `dotnet-reportgenerator-globaltool` nur in der CI.
- Abhängigkeiten: Testprojekt aus #13 bzw. #6. Issue #7 (CI und Repository-Regeln) legt die allgemeine CI an; diese Change bleibt ein eigener Workflow, damit sich die beiden nicht überschneiden.

## Außerhalb des Scopes

- Frontend-Coverage.
- Branch-Protection-Regeln (Issue #7). Ob der Coverage-Check als Pflicht-Check eingetragen wird, entscheidet #7 bzw. der Repo-Owner.
- Coverage-Ziele für Controller und Repositories.
