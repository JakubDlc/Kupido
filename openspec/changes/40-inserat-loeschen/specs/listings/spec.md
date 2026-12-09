## ADDED Requirements

### Requirement: REQ-INS-03 Inserat löschen

Der Besitzer SHALL sein eigenes Inserat über die API löschen können. Die API MUST nur dem Besitzer das Löschen erlauben; bei einem fremden Inserat MUST sie mit 403 als ProblemDetails antworten und das Inserat unverändert lassen. Ein unbekanntes Inserat MUST 404 liefern. Ohne Anmeldung MUST die API mit 401 antworten und nichts löschen. Gelöschte Inserate MUST über keine Abfrage auf die Inserate mehr auffindbar sein und dürfen daher in keiner Suche erscheinen.

#### Scenario: Besitzer löscht sein Inserat

- **GIVEN** ein angemeldeter Benutzer besitzt ein Inserat
- **WHEN** er es löscht
- **THEN** antwortet die API mit 204
- **AND** das Inserat ist nicht mehr gespeichert

#### Scenario: Gelöschtes Inserat erscheint nicht mehr in der Suche

- **GIVEN** ein Inserat wurde gelöscht
- **WHEN** nach Inseraten gesucht wird
- **THEN** enthält das Ergebnis das gelöschte Inserat nicht
- **AND** es existiert kein Datensatz des Inserats mehr, den eine Suche liefern könnte

#### Scenario: Fremdes Inserat löschen

- **GIVEN** ein angemeldeter Benutzer besitzt das Inserat nicht
- **WHEN** er es löscht
- **THEN** antwortet die API mit 403 als ProblemDetails
- **AND** das Inserat bleibt gespeichert

#### Scenario: Löschen ohne Anmeldung

- **GIVEN** ein Benutzer ist nicht angemeldet
- **WHEN** er ein Inserat löschen will
- **THEN** antwortet die API mit 401
- **AND** das Inserat bleibt gespeichert

#### Scenario: Unbekanntes Inserat löschen

- **GIVEN** ein angemeldeter Benutzer
- **WHEN** er ein nicht existierendes Inserat löscht
- **THEN** antwortet die API mit 404 als ProblemDetails

### Requirement: REQ-INS-03 Inserat als verkauft markieren

Der Besitzer SHALL sein eigenes Inserat als verkauft markieren können. Die Antwort MUST das Inserat mit `isSold: true` enthalten, und der Zustand MUST gespeichert sein. Die Markierung MUST nur dem Besitzer erlaubt sein; bei einem fremden Inserat MUST die API mit 403 als ProblemDetails antworten und das Inserat unverändert lassen. Ein unbekanntes Inserat MUST 404 liefern. Ohne Anmeldung MUST die API mit 401 antworten und nichts ändern.

#### Scenario: Besitzer markiert sein Inserat als verkauft

- **GIVEN** ein angemeldeter Benutzer besitzt ein Inserat
- **WHEN** er es als verkauft markiert
- **THEN** antwortet die API mit 200 und `isSold: true`
- **AND** die Datenbank enthält das Inserat als verkauft

#### Scenario: Fremdes Inserat als verkauft markieren

- **GIVEN** ein angemeldeter Benutzer besitzt das Inserat nicht
- **WHEN** er es als verkauft markiert
- **THEN** antwortet die API mit 403 als ProblemDetails
- **AND** das Inserat bleibt unverkauft

#### Scenario: Verkaufen ohne Anmeldung

- **GIVEN** ein Benutzer ist nicht angemeldet
- **WHEN** er ein Inserat als verkauft markieren will
- **THEN** antwortet die API mit 401 und ändert nichts

#### Scenario: Unbekanntes Inserat als verkauft markieren

- **GIVEN** ein angemeldeter Benutzer
- **WHEN** er ein nicht existierendes Inserat als verkauft markiert
- **THEN** antwortet die API mit 404 als ProblemDetails

#### Scenario: Erneutes Markieren als verkauft

- **GIVEN** ein Inserat ist bereits als verkauft markiert
- **WHEN** der Besitzer es erneut als verkauft markiert
- **THEN** antwortet die API mit 200 und `isSold: true`
