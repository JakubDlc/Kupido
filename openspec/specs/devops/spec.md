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
