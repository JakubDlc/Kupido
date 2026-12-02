## Purpose

Benutzer stellen gebrauchte Artikel als Inserate ein. Diese Capability beschreibt das Anlegen eines Inserats mit den Pflichtangaben und bis zu fünf Bildern.

## ADDED Requirements

### Requirement: REQ-INS-01 Inserat erstellen

Ein Benutzer SHALL ein Inserat mit Titel, Beschreibung, Preis, Kategorie, Ort und Zustand anlegen können. Alle sechs Angaben MUST vorhanden und nicht leer sein; fehlt eine davon oder ist sie leer, MUST die API mit 400 als ProblemDetails antworten und nichts speichern. Ein gültiges Inserat MUST gespeichert und mit 201 samt ID zurückgegeben werden.

#### Scenario: Inserat mit allen Pflichtfeldern anlegen

- **GIVEN** ein Benutzer gibt Titel, Beschreibung, Preis, Kategorie, Ort und Zustand an
- **WHEN** er das Inserat anlegt
- **THEN** antwortet die API mit 201 und dem gespeicherten Inserat samt ID
- **AND** das Inserat liegt mit diesen Angaben in der Datenbank

#### Scenario: Pflichtfeld fehlt

- **GIVEN** ein Benutzer lässt Titel, Beschreibung, Preis, Kategorie, Ort oder Zustand weg
- **WHEN** er das Inserat anlegt
- **THEN** antwortet die API mit 400 als ProblemDetails
- **AND** es wird kein Inserat gespeichert

#### Scenario: Pflichtfeld ist leer

- **GIVEN** ein Benutzer gibt als Titel nur Leerzeichen an
- **WHEN** er das Inserat anlegt
- **THEN** antwortet die API mit 400 als ProblemDetails und speichert nichts

#### Scenario: Ungültiger Preis

- **GIVEN** ein Benutzer gibt einen Preis kleiner als 0,01 an
- **WHEN** er das Inserat anlegt
- **THEN** antwortet die API mit 400 als ProblemDetails und speichert nichts

### Requirement: REQ-INS-01 Bis zu fünf Bilder

Ein Inserat SHALL bis zu fünf Bilder annehmen können. Mehr als fünf Bilder MUST die API mit 400 als ProblemDetails ablehnen, ohne das Inserat zu speichern.

#### Scenario: Fünf Bilder anlegen

- **GIVEN** ein Benutzer gibt fünf Bilder an
- **WHEN** er das Inserat anlegt
- **THEN** antwortet die API mit 201 und das gespeicherte Inserat enthält alle fünf Bilder

#### Scenario: Sechs Bilder anlegen

- **GIVEN** ein Benutzer gibt sechs Bilder an
- **WHEN** er das Inserat anlegt
- **THEN** antwortet die API mit 400 als ProblemDetails und es wird kein Inserat gespeichert
