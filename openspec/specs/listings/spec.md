# listings Specification

## Purpose
Benutzer stellen gebrauchte Artikel als Inserate ein. Diese Capability beschreibt das Anlegen eines Inserats mit Pflichtangaben, Bildern und dem Verkäufer, dem das Inserat gehört.

## Requirements

### Requirement: REQ-INS-01 Verkäufer am Inserat

Jedes Inserat SHALL genau einen Verkäufer haben: den Benutzer, der es angelegt hat. Die API MUST den Verkäufer aus der Anmeldung übernehmen und eine vom Client mitgeschickte Verkäufer-ID ignorieren. Die Antwort beim Anlegen MUST die ID des Verkäufers als `sellerId` enthalten.

#### Scenario: Verkäufer ist der eingeloggte Benutzer

- **GIVEN** ein Benutzer ist eingeloggt
- **WHEN** er ein gültiges Inserat anlegt
- **THEN** antwortet die API mit 201 und `sellerId` ist seine Benutzer-ID
- **AND** das gespeicherte Inserat hat ihn als Verkäufer

#### Scenario: Mitgeschickte fremde Verkäufer-ID wird ignoriert

- **GIVEN** ein Benutzer ist eingeloggt
- **WHEN** er ein gültiges Inserat mit der `sellerId` eines anderen Benutzers anlegt
- **THEN** antwortet die API mit 201 und `sellerId` ist seine eigene Benutzer-ID
- **AND** das gespeicherte Inserat hat ihn als Verkäufer, nicht den anderen Benutzer

### Requirement: REQ-INS-01 Anlegen nur mit Anmeldung

Nur eingeloggte Benutzer SHALL Inserate anlegen können. Ohne Anmeldung MUST die API mit 401 antworten und nichts speichern.

#### Scenario: Nicht eingeloggt

- **GIVEN** ein Client ohne Anmeldung
- **WHEN** er ein gültiges Inserat anlegt
- **THEN** antwortet die API mit 401
- **AND** es wird kein Inserat gespeichert
