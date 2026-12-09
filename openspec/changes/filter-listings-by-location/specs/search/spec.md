# Spec Delta

## Purpose

Die Suchfunktion ermöglicht es, Inserate anhand einer Ortsangabe einzugrenzen. Teilangaben sollen auch dann Treffer liefern, wenn der gespeicherte Ortswert weitere Ortsdetails enthält.

## ADDED Requirements

### Requirement: REQ-SRCH-04 Inserate nach Ort filtern
Der Endpunkt `GET /api/listings` MUST einen optionalen Parameter `location` unterstützen. Der Ortsvergleich erfolgt ohne Beachtung der Groß-/Kleinschreibung und findet die Angabe innerhalb des gespeicherten Ortswerts.

#### Scenario: Filtern nach vollständigem oder teilweisem Ort
- **WHEN** eine Anfrage eine nicht-leere Ortsangabe enthält
- **THEN** enthält `items` nur Inserate, deren Ortswert die Angabe ohne Beachtung der Groß-/Kleinschreibung enthält

#### Scenario: Ohne Ortsangabe
- **WHEN** eine Anfrage keine nicht-leere Ortsangabe enthält
- **THEN** bleibt das bisherige Suchverhalten ohne Ortsfilter erhalten

#### Scenario: Ortsfilter mit weiteren Kriterien und Paging
- **WHEN** eine Anfrage Ort, weitere Suchkriterien und Paging-Parameter enthält
- **THEN** werden Trefferzahl und Seiten aus den Ergebnissen nach Anwendung aller Filter berechnet
