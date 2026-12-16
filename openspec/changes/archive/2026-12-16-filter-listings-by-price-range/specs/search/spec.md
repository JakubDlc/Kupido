# Spec Delta

## Purpose

Die Suchfunktion ermöglicht es, Inserate mit einer unteren und/oder oberen Preisgrenze einzugrenzen. Preisgrenzen können zusammen mit anderen Suchkriterien verwendet werden.

## ADDED Requirements

### Requirement: REQ-SRCH-03 Inserate nach Preisspanne filtern
Der Endpunkt `GET /api/listings` MUST optionale Parameter `minPrice` und `maxPrice` unterstützen. Angegebene Grenzen sind inklusiv und müssen gemeinsam mit anderen Suchkriterien angewendet werden.

#### Scenario: Filtern mit minimalem und maximalem Preis
- **WHEN** eine Anfrage beide Preisgrenzen enthält
- **THEN** enthält `items` nur Inserate mit einem Preis größer oder gleich `minPrice` und kleiner oder gleich `maxPrice`

#### Scenario: Filtern mit nur einer Preisgrenze
- **WHEN** eine Anfrage nur `minPrice` oder nur `maxPrice` enthält
- **THEN** enthält `items` nur Inserate, die die angegebene inklusive Preisgrenze erfüllen

#### Scenario: Ohne Preisgrenzen
- **WHEN** eine Anfrage weder `minPrice` noch `maxPrice` enthält
- **THEN** bleibt das bisherige Suchverhalten ohne Preisfilter erhalten

#### Scenario: Preisfilter mit weiteren Kriterien und Paging
- **WHEN** eine Anfrage Preisgrenzen, weitere Suchkriterien und Paging-Parameter enthält
- **THEN** werden Trefferzahl und Seiten aus den Ergebnissen nach Anwendung aller Filter berechnet
