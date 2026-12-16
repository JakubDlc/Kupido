## ADDED Requirements

### Requirement: CI und geschützter Hauptbranch (REQ-NF-05)

Kupido SHALL bei Pull Requests gegen `main` und bei Pushes auf `main` Frontend, Backend und Compose prüfen. GitHub SHALL Änderungen an `main` nur über Pull Requests mit einem unabhängigen Review, geklärten Review-Konversationen und erfolgreichen Pflichtchecks zulassen. Direkte Pushes, Force-Pushes und Löschung von `main` SHALL blockiert werden.

#### Scenario: Automatischer CI-Lauf

- **GIVEN** die Projektkomponenten liegen im Repository vor
- **WHEN** ein Pull Request gegen `main` geöffnet oder aktualisiert wird oder ein Commit auf `main` landet
- **THEN** laufen Angular-Build, Unit- und Browser-Tests, .NET-Build und -Tests sowie der Compose-Smoke-Test
- **AND** ein fehlgeschlagener Build oder Test führt zum Fehlschlag des jeweiligen Checks

#### Scenario: Merge-Sperre und Branch-Schutz

- **GIVEN** das Ruleset für `main` ist aktiv
- **WHEN** Review, geklärte Konversationen oder erfolgreiche Pflichtchecks fehlen
- **THEN** blockiert GitHub den Merge
- **AND** GitHub blockiert direkte Pushes, Force-Pushes und Löschung von `main`

### Requirement: Mindestabdeckung der fachlichen Services (REQ-NF-03)

Die CI SHALL ausführbare Zeilen fachlicher Services anhand von Cobertura auswerten, den Messwert anzeigen und die Rohberichte bereitstellen. Die Mindestabdeckung SHALL 70 Prozent betragen.

#### Scenario: Schwelle auswerten

- **GIVEN** fachliche Services und vollständige Cobertura-Messdaten liegen vor
- **WHEN** die CI die eindeutigen ausführbaren Service-Zeilen auswertet
- **THEN** besteht die Prüfung bei mindestens 70 Prozent
- **AND** unter 70 Prozent schlägt sie fehl

#### Scenario: Messdaten fehlen

- **GIVEN** der Backend-Testlauf liefert keinen Cobertura-Bericht oder Messdaten eines fachlichen Service fehlen
- **WHEN** die Auswertung läuft
- **THEN** schlägt die Prüfung fehl

#### Scenario: Fachliche Service-Schicht fehlt

- **GIVEN** ein Cobertura-Bericht aus dem Testlauf liegt vor und es gibt keine fachlichen Services
- **WHEN** die Auswertung läuft
- **THEN** meldet sie die Coverage-Anforderung als noch nicht abnehmbar
