# Proposal

## Why

Issue #33 (`REQ-SRCH-06`) verlangt neben der bestehenden Sortierung nach neuesten Inseraten auch eine Sortierung nach Preis. Dadurch können Benutzer Suchergebnisse passend zu ihrer Kaufabsicht ordnen.

## What Changes

- Ergänzt `GET /api/listings` um die optionale Sortierauswahl `sort` mit `newest`, `price_asc` und `price_desc`; ohne Angabe bleibt die neueste Sortierung der Standard.
- Legt eine stabile Reihenfolge für gleichwertige Sortierwerte fest und deckt die Optionen mit REQ-markierten Integrationstests ab.

Außerhalb des Scopes liegen eine Sortier-UI, neue Sortierkriterien und Änderungen an Inseraten oder Datenbankschema.

## Capabilities

### New Capabilities

- `search`: Ergebnisse nach Erstellungsdatum und Preis sortieren.

### Modified Capabilities

Keine. Die Such-Capability wird in einer separaten Änderung eingeführt und ist noch nicht in `openspec/specs/` vorhanden.

## Impact

- API: `GET /api/listings` erhält den optionalen Query-Parameter `sort`.
- Backend: Such-DTO, Service/Repository und PostgreSQL-Integrationstests.
- Es sind keine Datenbankmigrationen, neuen Abhängigkeiten oder Änderungen an `docker-compose` erforderlich.
