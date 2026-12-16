# Spec Delta

## ADDED Requirements

### Requirement: REQ-NF-03 Browser-Tests gegen echte API

Die CI SHALL die Playwright-Tests mit laufender API und PostgreSQL ausführen, damit Browser-Tests echte Anfragen senden und gespeicherte Daten prüfen können.

#### Scenario: Frontend-Job startet die API

- **GIVEN** ein Pull Request gegen `main` wird geöffnet oder aktualisiert
- **WHEN** der Job `Frontend build and tests` läuft
- **THEN** startet er PostgreSQL und die API auf Port 5000
- **AND** `npm run test:e2e` läuft gegen diese API

#### Scenario: API nicht erreichbar

- **GIVEN** die API startet nicht oder wird nicht rechtzeitig bereit
- **WHEN** der Job die Browser-Tests vorbereitet
- **THEN** bricht der Job mit dem API-Log ab, statt die Tests ohne Backend laufen zu lassen
