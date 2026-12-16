# Spec Delta

## Purpose

Die Suchfunktion ermöglicht es, Inserate nach dem angegebenen Zustand einzugrenzen. Der Zustandsfilter kann zusammen mit den anderen Suchkriterien verwendet werden.

## ADDED Requirements

### Requirement: REQ-SRCH-05 Inserate nach Zustand filtern
Der Endpunkt `GET /api/listings` MUST einen optionalen Parameter `condition` unterstützen und nur Inserate mit exakt passendem Zustand zurückgeben. Der Vergleich ignoriert Groß-/Kleinschreibung.

#### Scenario: Filtern nach Zustand
- **WHEN** eine Anfrage einen nicht-leeren Zustand enthält
- **THEN** enthält `items` nur Inserate mit exakt passendem Zustand ohne Beachtung der Groß-/Kleinschreibung

#### Scenario: Ohne Zustandsangabe
- **WHEN** eine Anfrage keine nicht-leere Zustandsangabe enthält
- **THEN** bleibt das bisherige Suchverhalten ohne Zustandsfilter erhalten

#### Scenario: Zustandsfilter mit weiteren Kriterien und Paging
- **WHEN** eine Anfrage Zustand, weitere Suchkriterien und Paging-Parameter enthält
- **THEN** werden Trefferzahl und Seiten aus den Ergebnissen nach Anwendung aller Filter berechnet
