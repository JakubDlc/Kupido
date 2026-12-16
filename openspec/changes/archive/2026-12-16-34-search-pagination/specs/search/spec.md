# Spec Delta

## Purpose

Die Suchfunktion liefert Ergebnisse in begrenzten Seiten und stellt Metadaten bereit, damit Clients Trefferzahl und Seiten zuverlässig navigieren können.

## ADDED Requirements

### Requirement: REQ-SRCH-07 Suchergebnisse paginieren
`GET /api/listings` MUST über `page` und `pageSize` paginierte Ergebnisse mit `items`, `page`, `pageSize`, `totalCount` und `totalPages` liefern. Standardwerte sind `page=1` und `pageSize=20`; gültig sind `page >= 1` und `1 <= pageSize <= 50`.

#### Scenario: Standardwerte verwenden
- **WHEN** eine Anfrage weder `page` noch `pageSize` enthält
- **THEN** liefert die Antwort `page=1` und `pageSize=20`

#### Scenario: Angeforderte Seite liefern
- **WHEN** eine Anfrage gültige Werte für `page` und `pageSize` enthält
- **THEN** enthält `items` nur die Ergebnisse der angeforderten Seite und die Antwort weist die Gesamtzahl und Gesamtseiten aus

#### Scenario: Paging nach Anwendung kombinierter Filter
- **WHEN** eine Anfrage mehrere Suchfilter und Paging-Parameter kombiniert
- **THEN** werden `items`, `totalCount` und `totalPages` anhand der Ergebnisse nach Anwendung aller Filter berechnet

#### Scenario: Ungültige Paging-Werte
- **WHEN** `page` kleiner als 1 oder `pageSize` kleiner als 1 oder größer als 50 ist, oder ein Parameter keine Ganzzahl ist
- **THEN** antwortet der Endpunkt mit HTTP 400 und einem Validierungsfehler
