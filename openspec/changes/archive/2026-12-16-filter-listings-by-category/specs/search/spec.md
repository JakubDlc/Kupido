# Spec Delta

## Purpose

Die Suchfunktion ermöglicht es, Inserate nach einer ausgewählten Kategorie einzugrenzen. Der Kategorie-Filter kann mit der bestehenden Textsuche verwendet werden.

## ADDED Requirements

### Requirement: REQ-SRCH-02 Inserate nach Kategorie filtern
Der Endpunkt `GET /api/listings` MUST einen optionalen Kategorieparameter unterstützen und bei gesetztem Wert nur Inserate der exakt passenden Kategorie zurückgeben. Der Vergleich ignoriert Groß-/Kleinschreibung.

#### Scenario: Filtern nach Kategorie
- **WHEN** eine Anfrage eine Kategorie enthält
- **THEN** enthält `items` nur Inserate, deren Kategorie dem angegebenen Wert ohne Beachtung der Groß-/Kleinschreibung entspricht

#### Scenario: Kombination mit Textsuche
- **WHEN** eine Anfrage sowohl einen Suchbegriff als auch eine Kategorie enthält
- **THEN** enthält `items` nur Inserate, die den Suchbegriff in Titel oder Beschreibung und zugleich die angegebene Kategorie erfüllen

#### Scenario: Ohne Kategorie
- **WHEN** eine Anfrage keine nicht-leere Kategorie enthält
- **THEN** bleibt das bisherige Suchverhalten ohne Kategorieeinschränkung erhalten

#### Scenario: Paging mit Kategorie
- **WHEN** eine Anfrage eine Kategorie und Paging-Parameter enthält
- **THEN** werden Trefferzahl und Seiten aus den Ergebnissen nach Anwendung des Kategorie-Filters berechnet
