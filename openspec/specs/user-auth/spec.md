# user-auth Specification

## Purpose
Die Capability stellt eine sichere Identität für Benutzer bereit und ermöglicht authentifizierte Sitzungen für alle nachgelagerten Funktionen des Marktplatzes.

## Requirements

### Requirement: REQ-AUTH-01 Registrierung
Das System SHALL die Registrierung mit einer eindeutigen E-Mail-Adresse und einem mindestens acht Zeichen langen Passwort ermöglichen und SHALL das Passwort ausschließlich als BCrypt-Hash speichern.

#### Scenario: Erfolgreiche Registrierung
- **GIVEN** die E-Mail-Adresse ist noch nicht registriert und das Passwort ist mindestens acht Zeichen lang
- **WHEN** der Client `POST /api/auth/register` mit den Registrierungsdaten sendet
- **THEN** legt das System den Benutzer an, speichert keinen Klartext und antwortet ohne Passwort oder Passwort-Hash im Body mit HTTP 201

#### Scenario: Registrierung mit bereits verwendeter E-Mail-Adresse
- **GIVEN** für die E-Mail-Adresse existiert bereits ein Benutzer
- **WHEN** der Client `POST /api/auth/register` mit dieser E-Mail-Adresse sendet
- **THEN** antwortet das System mit HTTP 400 und einem verständlichen Validierungsfehler, ohne einen zweiten Benutzer anzulegen

#### Scenario: Passwort mit weniger als acht Zeichen
- **GIVEN** das übermittelte Passwort enthält weniger als acht Zeichen
- **WHEN** der Client `POST /api/auth/register` sendet
- **THEN** antwortet das System mit HTTP 400 und einem verständlichen Validierungsfehler, ohne einen Benutzer anzulegen

#### Scenario: Gehashte Speicherung des Passworts
- **GIVEN** eine Registrierung wird erfolgreich verarbeitet
- **WHEN** der Benutzer aus der Persistenz gelesen wird
- **THEN** ist der gespeicherte Wert ein verifizierbarer BCrypt-Hash und nicht das ursprüngliche Passwort

### Requirement: REQ-AUTH-02 Login und Logout
Das System SHALL gültige Zugangsdaten gegen den gespeicherten BCrypt-Hash prüfen, bei Erfolg einen JWT ausgeben und eine Logout-Aktion ermöglichen, die den bisherigen JWT im Frontend verwirft.

#### Scenario: Erfolgreicher Login
- **GIVEN** die E-Mail-Adresse existiert und das Passwort stimmt mit dem gespeicherten Hash überein
- **WHEN** der Client `POST /api/auth/login` mit den Zugangsdaten sendet
- **THEN** antwortet das System mit HTTP 200 und einem signierten JWT, der keine geheimen Passwortdaten enthält

#### Scenario: Login ohne konfigurierten Schlüssel in Development
- **GIVEN** die API läuft in der Umgebung Development, es ist kein JWT-Schlüssel konfiguriert, und der Benutzer ist registriert
- **WHEN** der Client `POST /api/auth/login` mit gültigen Zugangsdaten sendet
- **THEN** antwortet das System mit HTTP 200 und einem signierten JWT statt mit HTTP 500

#### Scenario: Login mit falschem Passwort
- **GIVEN** die E-Mail-Adresse existiert, aber das Passwort ist falsch
- **WHEN** der Client `POST /api/auth/login` sendet
- **THEN** antwortet das System mit HTTP 401 und gibt weder JWT noch Passwortdaten aus

#### Scenario: Login mit unbekannter E-Mail-Adresse
- **GIVEN** die E-Mail-Adresse ist nicht registriert
- **WHEN** der Client `POST /api/auth/login` sendet
- **THEN** antwortet das System mit HTTP 401 und gibt weder JWT noch Passwortdaten aus

#### Scenario: Erfolgreicher Logout
- **GIVEN** das Frontend besitzt einen JWT aus einer erfolgreichen Anmeldung
- **WHEN** der Benutzer die Logout-Funktion ausführt
- **THEN** entfernt das Frontend den JWT aus seiner Tokenablage und verwendet ihn bei nachfolgenden API-Aufrufen nicht mehr

### Requirement: REQ-NF-02 Sicherheit der Authentifizierung
Das System SHALL geschützte API-Endpunkte nur mit einem gültigen, nicht abgelaufenen JWT zugänglich machen und SHALL Geheimnisse sowie Passwortdaten niemals über die API offenlegen. Ist kein JWT-Schlüssel konfiguriert, MUST das System außerhalb von Production denselben Ersatzschlüssel zum Ausstellen und Prüfen verwenden; in Production MUST es den Start mit einer verständlichen Fehlermeldung verweigern.

#### Scenario: Zugriff auf geschützten Endpunkt mit gültigem JWT
- **GIVEN** der Client sendet einen gültigen, nicht abgelaufenen JWT im Bearer-Header
- **WHEN** der Client einen geschützten API-Endpunkt aufruft
- **THEN** verarbeitet das System die Anfrage authentifiziert und antwortet nicht mit HTTP 401

#### Scenario: Zugriff ohne JWT
- **GIVEN** der Client sendet keinen Bearer-Token
- **WHEN** der Client einen geschützten API-Endpunkt aufruft
- **THEN** lehnt das System die Anfrage mit HTTP 401 ab

#### Scenario: Zugriff mit ungültigem oder abgelaufenem JWT
- **GIVEN** der Client sendet einen ungültigen oder abgelaufenen Bearer-Token
- **WHEN** der Client einen geschützten API-Endpunkt aufruft
- **THEN** lehnt das System die Anfrage mit HTTP 401 ab

#### Scenario: Keine Offenlegung sensibler Authentifizierungsdaten
- **GIVEN** der Client ruft Registrierungs-, Login- oder Benutzerantworten ab
- **WHEN** das System eine Antwort erzeugt
- **THEN** enthält die Antwort weder Klartextpasswort, Passwort-Hash noch den geheimen JWT-Schlüssel

#### Scenario: Gleicher Ersatzschlüssel für Ausstellen und Prüfen
- **GIVEN** die API läuft in der Umgebung Development ohne konfigurierten JWT-Schlüssel
- **WHEN** der Client mit dem JWT aus einem erfolgreichen Login einen geschützten Endpunkt aufruft
- **THEN** verarbeitet das System die Anfrage authentifiziert und antwortet nicht mit HTTP 401

#### Scenario: Start in Production ohne Schlüssel
- **GIVEN** die API wird in der Umgebung Production gestartet und es ist kein JWT-Schlüssel konfiguriert
- **WHEN** die Anwendung startet
- **THEN** bricht der Start mit einer Fehlermeldung ab, die den fehlenden Schlüssel und die Konfigurationsvariable `Jwt__Key` bzw. `JWT_KEY` nennt
- **AND** die API nimmt keine Anfragen an
