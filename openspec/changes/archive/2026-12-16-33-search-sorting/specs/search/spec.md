# Spec Delta

## Purpose

Die Suchfunktion erlaubt es, Inserate nach Aktualität oder Preis zu ordnen, damit Benutzer die Suchergebnisse passend zu ihrer Kaufabsicht durchsuchen können.

## ADDED Requirements

### Requirement: REQ-SRCH-06 Suchergebnisse sortieren
Der Endpunkt `GET /api/listings` MUST die Sortierung über den optionalen Parameter `sort` unterstützen. Zulässige Werte sind `newest`, `price_asc` und `price_desc`; fehlender Wert verwendet `newest`. Werte werden ohne Beachtung der Groß-/Kleinschreibung erkannt; unbekannte Werte führen zu HTTP 400.

#### Scenario: Neueste Inserate zuerst
- **WHEN** `sort` fehlt oder `newest` enthält
- **THEN** erscheinen Inserate nach Erstellungsdatum absteigend und bei Gleichstand nach ID aufsteigend

#### Scenario: Preis aufsteigend
- **WHEN** `sort=price_asc` angegeben ist
- **THEN** erscheinen Inserate nach Preis aufsteigend, bei gleichem Preis nach Erstellungsdatum absteigend und bei weiterem Gleichstand nach ID aufsteigend

#### Scenario: Preis absteigend
- **WHEN** `sort=price_desc` angegeben ist
- **THEN** erscheinen Inserate nach Preis absteigend, bei gleichem Preis nach Erstellungsdatum absteigend und bei weiterem Gleichstand nach ID aufsteigend

#### Scenario: Sortierung mit Filtern und Paging
- **WHEN** eine Anfrage Sortierung, Suchfilter und Paging-Parameter kombiniert
- **THEN** werden zuerst alle Suchfilter angewendet und anschließend die gefilterten Ergebnisse sortiert und paginiert

#### Scenario: Unbekannte Sortierung
- **WHEN** `sort` einen nicht unterstützten Wert enthält
- **THEN** antwortet der Endpunkt mit HTTP 400 und einem Validierungsfehler
