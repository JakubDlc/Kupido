## ADDED Requirements

### Requirement: REQ-INS-03 Inserat mit Konversationen nicht löschen

Existiert zu einem Inserat mindestens eine Konversation, MUST die API das Löschen ablehnen und mit 409 Conflict als `ProblemDetails` antworten. Die Antwort MUST den Grund nennen und einen Ausweg anbieten. Inserat, Konversationen und Nachrichten MUST dabei unverändert erhalten bleiben. Ein Inserat ohne Konversation MUST weiterhin gelöscht werden.

#### Scenario: Besitzer löscht Inserat mit Konversation

- **GIVEN** ein angemeldeter Benutzer besitzt ein Inserat, zu dem ein Käufer bereits eine Nachricht geschickt hat
- **WHEN** der Besitzer das Inserat löscht
- **THEN** antwortet die API mit 409 als ProblemDetails
- **AND** die Antwort nennt die Konversation als Grund
- **AND** das Inserat, die Konversation und die Nachricht sind weiterhin gespeichert

#### Scenario: Inserat ohne Konversation wird weiterhin gelöscht

- **GIVEN** ein angemeldeter Benutzer besitzt ein Inserat ohne Konversationen
- **WHEN** er es löscht
- **THEN** antwortet die API mit 204
- **AND** das Inserat ist nicht mehr gespeichert
