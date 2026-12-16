# Spec Delta

## ADDED Requirements

### Requirement: REQ-INS-01 Inserat im Browser anlegen

Der Ablauf „Inserat über das Formular anlegen“ SHALL durch einen Playwright-Test gegen die laufende API abgesichert werden. Der Test MUST sich als echter Benutzer anmelden, das Formular unter `/listings/create` ausfüllen, absenden und die Detailseite des angelegten Inserats prüfen.

#### Scenario: Gültiges Inserat anlegen

- **GIVEN** ein angemeldeter Benutzer öffnet das Formular unter `/listings/create`
- **WHEN** er alle Pflichtfelder und eine Bild-URL ausfüllt und das Formular absendet
- **THEN** wird er auf `/listings/{id}` weitergeleitet
- **AND** die Detailseite zeigt Titel, Preis, Ort, Zustand und Beschreibung
- **AND** die Erfolgsmeldung „Inserat erstellt.“ erscheint
- **AND** `GET /api/listings/{id}` liefert dasselbe Inserat mit Titel und Preis

#### Scenario: Fehlende Weiterleitung

- **GIVEN** nach dem Absenden wird nicht auf die Detailseite navigiert
- **WHEN** der Browser-Test den Ablauf ausführt
- **THEN** schlägt der Test fehl, weil die erwartete URL `/listings/{id}` nicht erreicht wird

#### Scenario: Browserfehler

- **GIVEN** der Ablauf läuft durch
- **WHEN** der Browser einen Konsolen- oder Seitenfehler meldet
- **THEN** schlägt der Test fehl
