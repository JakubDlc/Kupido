# Tasks

Seit PR #51 (#7) gibt es `.github/workflows/ci.yml` mit Coverage-Messung, 70-%-Grenze, Job-Zusammenfassung und Artefakt. Diese Change ergänzt nur, was noch fehlt.

## 1. Workflow

- [x] 1.1 Backend-Tests mit Coverage-Sammlung bei jedem PR gegen `main`: erledigt durch PR #51 im Job `Backend build and tests` von `.github/workflows/ci.yml` (kein eigener Workflow `backend-coverage.yml`)
- [x] 1.2 Job-Zusammenfassung mit der Service-Abdeckung und Artefakt `backend-test-results` (`if: always()`): erledigt durch PR #51 (REQ-NF-03)
- [x] 1.3 ReportGenerator-Schritt im bestehenden Job ergänzen, der den HTML-Bericht nach `coverage-report/` ins Artefakt `backend-test-results` legt; im PR ist das Artefakt herunterladbar (REQ-NF-03). Nachweis: PR #52, Lauf [47127098292](https://github.com/JakubDlc/Kupido/actions/runs/47127098292)

## 2. Schwelle Service-Schicht

- [x] 2.1 Schwellen-Prüfung mit 70 % (`scripts/service_coverage.py`) und Tests über und unter 70 % (`scripts/test_service_coverage.py`, laufen in der CI): erledigt durch PR #51 (REQ-NF-03)
- [x] 2.2 Nachweis im PR: ein absichtlich fehlschlagender Test lässt den Check fehlschlagen, das Artefakt wird trotzdem hochgeladen; Lauf-Links im PR dokumentieren (REQ-NF-03). Nachweis: PR #52, roter Lauf [47127497598](https://github.com/JakubDlc/Kupido/actions/runs/47127497598) mit `CiFailureProofTests`, danach per Revert entfernt

## 3. Doku

- [x] 3.1 Abschnitt „Coverage in CI“ in `docs/testing.md` (wo der Bericht zu finden ist, wie die Schwelle gilt) mit Verweis auf `docs/ci.md`; `docs/testing.md` ist bereits aus dem README verlinkt

## 4. Abschluss

- [x] 4.1 `dotnet build backend` und `dotnet test backend` sind grün, alle drei Checks von `Kupido CI` sind im PR grün (der Compose-Smoke-Test prüft `docker compose up`)
