## Purpose

Benutzer stellen gebrauchte Artikel als Inserate ein. Diese Capability beschreibt das Bearbeiten eines Inserats durch seinen Besitzer.

## ADDED Requirements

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
