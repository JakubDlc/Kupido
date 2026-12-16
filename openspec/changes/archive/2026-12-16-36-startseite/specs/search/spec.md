# Spec Delta

## Purpose

Die Startseite bietet eine nutzbare Oberfläche für Suche, Filterung, Sortierung und seitenweise Ergebnisnavigation.

## ADDED Requirements

### Requirement: REQ-SRCH-09 Startseite mit Liste und Filterleiste
Die Startseite MUST bestehende Inserate über die Such-API laden und mit einer Filterleiste, Sortierung und Pagination darstellen.

#### Scenario: Inserateliste initial laden
- **WHEN** die Startseite geöffnet wird
- **THEN** werden die ersten paginierten Inserate geladen und als Karten angezeigt

#### Scenario: Filterkombination anwenden
- **WHEN** Suchbegriff, Kategorie, Ort, Zustand oder Preisgrenzen gesetzt und angewendet werden
- **THEN** wird eine neue Anfrage mit allen aktiven Kriterien und Seite 1 gesendet

#### Scenario: Sortierung anwenden
- **WHEN** eine Sortieroption ausgewählt wird
- **THEN** wird die Ergebnisliste mit dem entsprechenden Sortierparameter neu geladen

#### Scenario: Seite wechseln
- **WHEN** der Nutzer die nächste oder vorherige Seite auswählt
- **THEN** wird die angeforderte Seite unter Beibehaltung der aktiven Filter geladen

#### Scenario: Kein Ergebnis anzeigen
- **WHEN** eine Suche keine Inserate findet
- **THEN** wird ein verständlicher Leerzustand angezeigt

#### Scenario: Fehler anzeigen
- **WHEN** das Laden der Inserate fehlschlägt
- **THEN** wird eine verständliche Fehlermeldung angezeigt
