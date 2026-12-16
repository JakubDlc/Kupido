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
