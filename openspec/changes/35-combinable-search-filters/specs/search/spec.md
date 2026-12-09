# Spec Delta

## Purpose

Die Suchfunktion ermöglicht, mehrere Suchkriterien gleichzeitig anzuwenden, damit Ergebnisse alle ausgewählten Einschränkungen erfüllen.

## ADDED Requirements

### Requirement: REQ-SRCH-08 Suchfilter kombinieren
`GET /api/listings` MUST die angegebenen Filter `q`, `category`, `location`, `condition`, `minPrice` und `maxPrice` gemeinsam anwenden. Ein Inserat wird nur zurückgegeben, wenn es jedes gesetzte Kriterium erfüllt.

#### Scenario: Alle Suchfilter gemeinsam anwenden
- **WHEN** eine Anfrage Suchbegriff, Kategorie, Ort, Zustand und Preisgrenzen enthält
- **THEN** enthält `items` nur Inserate, die alle angegebenen Kriterien erfüllen

#### Scenario: Ein Kriterium passt nicht
- **WHEN** ein Inserat mindestens eines der gesetzten Suchkriterien nicht erfüllt
- **THEN** erscheint dieses Inserat nicht in `items`

#### Scenario: Trefferzahl und Paging nach kombinierten Filtern
- **WHEN** mehrere Filter zusammen mit Paging-Parametern angegeben werden
- **THEN** werden `totalCount`, `totalPages` und `items` aus den Ergebnissen nach Anwendung aller Filter berechnet

#### Scenario: Nicht gesetzte Filter
- **WHEN** eine Anfrage nur einen Teil der verfügbaren Filter enthält
- **THEN** werden nur die angegebenen Filter angewendet und die übrigen Suchkriterien bleiben unbeschränkt
