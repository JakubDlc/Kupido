# devops Specification

## Purpose
Reproduzierbare lokale Entwicklungs- und Demo-Umgebung für alle Kupido-Dienste.

## Requirements

### Requirement: REQ-NF-04 Gemeinsamer Start mit Docker Compose
Ein frischer Checkout SHALL mit `docker compose up` die Dienste Frontend, Backend und PostgreSQL ohne lokal installiertes Angular oder .NET starten. Die Datenbank SHALL ein persistentes benanntes Volume nutzen.

#### Scenario: Anwendung und API sind nach einem frischen Start erreichbar
- **GIVEN** Docker mit Compose ist installiert und das Repository wurde frisch geklont
- **WHEN** `docker compose up` ausgeführt wird
- **THEN** Frontend, Backend und PostgreSQL werden gesund, PostgreSQL akzeptiert Verbindungen, und der Browser kann die Oberfläche sowie `GET /api/health` am selben Origin erreichen
- **AND** PostgreSQL speichert seine Daten im benannten Volume

#### Scenario: Direkt aufgerufene Angular-Route
- **GIVEN** die Compose-Umgebung ist gestartet
- **WHEN** der Browser direkt `/login` abruft
- **THEN** der Webserver liefert die Angular-Anwendung

#### Scenario: Unbekannter API-Pfad
- **GIVEN** die Compose-Umgebung ist gestartet
- **WHEN** ein unbekannter Pfad unter `/api/` aufgerufen wird
- **THEN** liefert das Backend HTTP 404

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

#### Scenario: Messdaten fehlen

- **GIVEN** der Backend-Testlauf liefert keinen Cobertura-Bericht oder Messdaten eines fachlichen Service fehlen
- **WHEN** die Auswertung läuft
- **THEN** schlägt die Prüfung fehl

#### Scenario: Fachliche Service-Schicht fehlt

- **GIVEN** ein Cobertura-Bericht aus dem Testlauf liegt vor und es gibt keine fachlichen Services
- **WHEN** die Auswertung läuft
- **THEN** meldet sie die Coverage-Anforderung als noch nicht abnehmbar
