## Purpose

Gemeinsame Infrastruktur, mit der alle Teams Backend-Anforderungen über automatisierte Integrationstests nachweisen können.

## ADDED Requirements

### Requirement: REQ-NF-03 Coverage-Bericht im Pull Request
Für jeden Pull Request gegen `main` SHALL die CI die Backend-Tests mit Coverage-Messung ausführen und einen Coverage-Bericht als herunterladbares Artefakt am Workflow-Lauf des PRs bereitstellen. Eine Zusammenfassung mit der Zeilenabdeckung der Service-Schicht MUST ohne Download in der Job-Übersicht sichtbar sein.

#### Scenario: Bericht als Artefakt
- **WHEN** ein Pull Request gegen `main` geöffnet oder aktualisiert wird
- **THEN** läuft der Coverage-Workflow
- **AND** der Lauf enthält ein Artefakt `coverage-report` mit dem HTML-Bericht

#### Scenario: Zusammenfassung sichtbar
- **WHEN** der Coverage-Workflow eines PRs abgeschlossen ist
- **THEN** zeigt die Job-Übersicht die Zeilenabdeckung der Service-Schicht in Prozent und das Ziel von 70 %

### Requirement: REQ-NF-03 Mindestabdeckung der Service-Schicht
Die CI SHALL prüfen, dass die Zeilenabdeckung der Service-Schicht mindestens 70 % beträgt. Liegt sie darunter, MUST der Coverage-Check des PRs fehlschlagen.

#### Scenario: Ziel erreicht
- **GIVEN** die Service-Schicht hat 70 % oder mehr Zeilenabdeckung
- **WHEN** der Coverage-Workflow läuft
- **THEN** ist der Check erfolgreich

#### Scenario: Ziel verfehlt
- **GIVEN** die Service-Schicht hat weniger als 70 % Zeilenabdeckung
- **WHEN** der Coverage-Workflow läuft
- **THEN** schlägt der Check fehl und die Zusammenfassung nennt den erreichten Wert

#### Scenario: Fehlschlagende Tests
- **WHEN** mindestens ein Backend-Test fehlschlägt
- **THEN** schlägt der Check fehl und der Bericht wird trotzdem als Artefakt hochgeladen
