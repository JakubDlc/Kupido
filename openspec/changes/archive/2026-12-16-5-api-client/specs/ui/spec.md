## ADDED Requirements

### Requirement: REST als Datenzugriff (REQ-NF-01)

Das Frontend SHALL typisierte REST-Aufrufe über Angular HttpClient und eine konfigurierbare relative API-Basis senden.

#### Scenario: Anfragen mit Query und Nutzdaten

- **GIVEN** die API-Basis ist konfiguriert
- **WHEN** ein Feature GET, POST, PUT, PATCH oder DELETE über den gemeinsamen Client ausführt
- **THEN** verwendet die Anfrage die konfigurierte Basis und überträgt Query-Parameter einschließlich mehrerer Werte
- **AND** POST, PUT und PATCH übertragen JSON oder FormData mit dem passenden Content-Type
- **AND** der Endpunkt bleibt innerhalb der REST-Basis

#### Scenario: JWT bei geschützten API-Aufrufen

- **GIVEN** die bestehende Authentifizierung hat einen Token gespeichert
- **WHEN** eine Anfrage an einen geschützten REST-Endpunkt, einen öffentlichen Auth-Endpunkt oder eine fremde URL geht
- **THEN** hängt der bestehende JWT-Interceptor den Token an API-Anfragen unterhalb der Basis an, mit Ausnahme von Login und Registrierung

### Requirement: Verständliche API-Fehler (REQ-UI-02)

Kupido SHALL HTTP- und Netzwerkfehler mit verständlichen deutschen Meldungen behandeln und die gemeinsame Toast-Komponente verwenden.

#### Scenario: Globale Fehler und Feldfehler

- **GIVEN** eine REST-Anfrage schlägt mit einem HTTP- oder Netzwerkfehler fehl
- **WHEN** der Client den Fehler normalisiert
- **THEN** liefert er Status, sichere deutsche Meldung und bei einer Validierungsantwort gegebenenfalls sichere Feldmeldungen
- **AND** der globale Toast zeigt identische aktive Meldungen einmal an und lässt sich schließen

#### Scenario: Anmeldung mit ungültigen Zugangsdaten

- **GIVEN** die Anmeldung ist für Inline-Fehler konfiguriert
- **WHEN** die API den Anmeldeversuch mit HTTP 401 ablehnt
- **THEN** zeigt das Formular eine deutsche Meldung zu den Zugangsdaten ohne Zugriff auf interne Fehlerdetails
- **AND** die Anmeldeseite bleibt sichtbar und es erscheint kein zusätzlicher Toast
