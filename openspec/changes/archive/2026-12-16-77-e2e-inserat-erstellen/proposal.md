# Proposal

## Warum

Issue #77 (REQ-INS-01, AP 4.1). Der Ablauf „Inserat über das Formular anlegen“ ist durch Angular-Component-Tests und Backend-Integrationstests abgedeckt, aber nicht im Browser. Fehler zwischen Formular, Routing, Dev-Proxy und Detailseite – etwa eine fehlende Weiterleitung nach dem Absenden – würden dabei nicht auffallen. Der bestehende Playwright-Lauf prüft nur das Shell-Layout und direkte Routen ohne API.

## Änderungen

- Neuer Playwright-Test `frontend/e2e/listing-create.spec.ts`: ein echter Benutzer wird über die API registriert und angemeldet, das Formular unter `/listings/create` wird im Browser ausgefüllt und abgesendet, danach werden Weiterleitung und Detailseite geprüft.
- Der Frontend-Job der CI startet für die Browser-Tests PostgreSQL und die API auf Port 5000, damit der Dev-Proxy echte Anfragen weiterleiten kann.
- Keine Änderungen an Produktivcode, API, Datenmodell oder Oberfläche.

Betroffene REQ-IDs: REQ-INS-01 (Nachweis im Browser), REQ-NF-03 (Testinfrastruktur).

## Capabilities

### New Capabilities

### Modified Capabilities

- `listings`: Der Formular-Ablauf wird zusätzlich im Browser gegen die echte API nachgewiesen.
- `test-infrastructure`: Browser-Tests laufen mit einer echten API und Datenbank statt ohne Backend.

## Auswirkungen

- `frontend/e2e/listing-create.spec.ts` (neu).
- `.github/workflows/ci.yml`: Frontend-Job erhält einen PostgreSQL-Service, .NET-Setup und startet die API für `npm run test:e2e`.
- `openspec/changes/77-e2e-inserat-erstellen/`: Proposal, Design, Spec-Deltas und Tasks.

## Außerhalb des Scopes

- Änderungen an Formular, Routing, Validierung oder API.
- Auswahllisten für Kategorie und Zustand.
- Der große Bild-Platzhalter auf der Detailseite (separat zu klären).
- Aufräumen der Testdaten: Die CI-Datenbank ist flüchtig, lokal bleiben angelegte Inserate in der Entwicklungsdatenbank.
