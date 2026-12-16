# test-infrastructure Specification

## Purpose
Gemeinsame Infrastruktur, mit der alle Teams Backend-Anforderungen über automatisierte Integrationstests nachweisen können.

## Requirements

### Requirement: REQ-NF-03 Integrationstests gegen eine isolierte Testdatenbank
Backend-Integrationstests SHALL die API über HTTP ansprechen und dabei eine eigene, nur für den Testlauf erzeugte PostgreSQL-Datenbank mit dem aktuellen Schema verwenden. Die Entwicklungs- und Demo-Datenbank MUST durch Tests unverändert bleiben.

#### Scenario: Testlauf nutzt eigene Datenbank
- **GIVEN** Docker ist verfügbar
- **WHEN** `dotnet test backend` ausgeführt wird
- **THEN** laufen die Integrationstests gegen eine eigens gestartete PostgreSQL-Datenbank mit allen EF-Core-Migrations
- **AND** die Datenbank aus `docker compose` enthält danach keine Testdaten

#### Scenario: Tests sind voneinander unabhängig
- **GIVEN** ein Test hat Daten in der Testdatenbank angelegt
- **WHEN** der nächste Test startet
- **THEN** sieht dieser Test die Daten des vorherigen Tests nicht

### Requirement: REQ-NF-03 Test-User-Helper
Das Testprojekt SHALL einen Helper bereitstellen, mit dem ein Test einen HTTP-Client erhält, der als ein bestimmter Test-Benutzer angemeldet ist, sowie einen anonymen Client. Verschiedene Test-Benutzer MUST für die API unterscheidbar sein.

#### Scenario: Angemeldeter Test-Benutzer
- **WHEN** ein Test einen Client für einen Test-Benutzer anfordert und damit einen geschützten Endpunkt aufruft
- **THEN** behandelt die API die Anfrage als Anfrage dieses Benutzers und antwortet nicht mit 401

#### Scenario: Anonymer Client
- **WHEN** ein Test einen anonymen Client anfordert und damit einen geschützten Endpunkt aufruft
- **THEN** antwortet die API mit 401

#### Scenario: Zwei Benutzer sind unterscheidbar
- **GIVEN** ein Test hat Clients für die Test-Benutzer A und B
- **WHEN** beide denselben geschützten Endpunkt aufrufen, der die Identität des Aufrufers zurückgibt
- **THEN** erhält A die Identität von A und B die Identität von B

### Requirement: REQ-NF-03 Tests nach REQ-ID filterbar
Jeder Backend-Test SHALL über den Trait `Req` seiner REQ-ID zugeordnet sein, sodass Tests einer Anforderung gezielt ausgeführt werden können.

#### Scenario: Tests einer Anforderung ausführen
- **WHEN** `dotnet test backend --filter "Req=REQ-NF-03"` ausgeführt wird
- **THEN** laufen genau die Tests mit dem Trait `Req` = `REQ-NF-03`

### Requirement: REQ-NF-03 Coverage-Bericht im Pull Request
Für jeden Pull Request gegen `main` SHALL der Job `Backend build and tests` im Workflow `Kupido CI` die Backend-Tests mit Coverage-Messung ausführen und einen Coverage-Bericht als herunterladbares Artefakt am Workflow-Lauf des PRs bereitstellen. Eine Zusammenfassung mit der Zeilenabdeckung der Service-Schicht MUST ohne Download in der Job-Übersicht sichtbar sein.

#### Scenario: Bericht als Artefakt
- **WHEN** ein Pull Request gegen `main` geöffnet oder aktualisiert wird
- **THEN** läuft der Job `Backend build and tests`
- **AND** der Lauf enthält ein Artefakt `backend-test-results` mit den Cobertura-Dateien und dem HTML-Bericht im Ordner `coverage-report/`

#### Scenario: Zusammenfassung sichtbar
- **WHEN** der Job `Backend build and tests` eines PRs abgeschlossen ist
- **THEN** zeigt die Job-Übersicht die Zeilenabdeckung der Service-Schicht in Prozent und das Ziel von 70 %

### Requirement: REQ-NF-03 Mindestabdeckung der Service-Schicht
Die CI SHALL prüfen, dass die Zeilenabdeckung der fachlichen Services unter `backend/Kupido.Api/Services/` mindestens 70 % beträgt. Interfaces und `JwtTokenService.cs` zählen nicht dazu. Liegt sie darunter, MUST der Check `Backend build and tests` des PRs fehlschlagen.

#### Scenario: Ziel erreicht
- **GIVEN** die Service-Schicht hat 70 % oder mehr Zeilenabdeckung
- **WHEN** der Job `Backend build and tests` läuft
- **THEN** ist der Check erfolgreich

#### Scenario: Ziel verfehlt
- **GIVEN** die Service-Schicht hat weniger als 70 % Zeilenabdeckung
- **WHEN** der Job `Backend build and tests` läuft
- **THEN** schlägt der Check fehl und die Zusammenfassung nennt den erreichten Wert

#### Scenario: Fehlschlagende Tests
- **WHEN** mindestens ein Backend-Test fehlschlägt
- **THEN** schlägt der Check fehl und der Bericht wird trotzdem als Artefakt hochgeladen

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
