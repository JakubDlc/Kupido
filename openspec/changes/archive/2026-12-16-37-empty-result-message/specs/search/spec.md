# Spec Delta

## Purpose

Eine erfolgreiche Suche ohne Treffer zeigt eine verständliche Meldung an.

## ADDED Requirements

### Requirement: REQ-SRCH-10 Meldung bei leerem Ergebnis
Die Startseite MUST bei einer erfolgreichen Suche mit `items` ohne Einträge einen Leerzustand anzeigen.

#### Scenario: Keine Treffer gefunden
- **WHEN** die API eine erfolgreiche Antwort mit einer leeren Liste liefert
- **THEN** zeigt die Startseite eine Meldung wie `Keine Inserate gefunden` und einen Hinweis zum Ändern der Suche
