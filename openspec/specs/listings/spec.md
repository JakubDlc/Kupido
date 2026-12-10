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

### Requirement: REQ-INS-02 Inserat bearbeiten

Der Besitzer SHALL sein eigenes Inserat über die API bearbeiten können. Beim Anlegen durch einen angemeldeten Benutzer MUST dieser als Besitzer gespeichert werden. Die Bearbeitung MUST nur dem Besitzer erlaubt sein; bei einem fremden Inserat MUST die API mit 403 als ProblemDetails antworten und das Inserat unverändert lassen. Ein unbekanntes Inserat MUST 404 liefern. Ungültige Angaben MUST mit 400 als ProblemDetails abgelehnt werden, ohne das Inserat zu ändern.

#### Scenario: Besitzer bearbeitet sein Inserat

- **GIVEN** ein angemeldeter Benutzer besitzt ein Inserat
- **WHEN** er Titel, Beschreibung, Preis, Kategorie, Ort, Zustand und Bilder ändert
- **THEN** antwortet die API mit 200 und dem aktualisierten Inserat
- **AND** die Datenbank enthält die neuen Angaben

#### Scenario: Fremdes Inserat bearbeiten

- **GIVEN** ein angemeldeter Benutzer besitzt das Inserat nicht
- **WHEN** er es bearbeitet
- **THEN** antwortet die API mit 403 als ProblemDetails
- **AND** das Inserat bleibt unverändert

#### Scenario: Bearbeiten ohne Anmeldung

- **GIVEN** ein Benutzer ist nicht angemeldet
- **WHEN** er ein Inserat bearbeiten will
- **THEN** antwortet die API mit 401 und ändert nichts

#### Scenario: Unbekanntes Inserat bearbeiten

- **GIVEN** ein angemeldeter Benutzer
- **WHEN** er ein nicht existierendes Inserat bearbeitet
- **THEN** antwortet die API mit 404 als ProblemDetails

#### Scenario: Ungültige Angaben beim Bearbeiten

- **GIVEN** ein Besitzer lässt ein Pflichtfeld weg oder gibt mehr als fünf Bilder an
- **WHEN** er sein Inserat bearbeitet
- **THEN** antwortet die API mit 400 als ProblemDetails
- **AND** das Inserat bleibt unverändert

#### Scenario: Besitzer wird beim Anlegen gespeichert

- **GIVEN** ein angemeldeter Benutzer legt ein Inserat an
- **WHEN** das Inserat gespeichert wird
- **THEN** ist dieser Benutzer als Besitzer des Inserats eingetragen
