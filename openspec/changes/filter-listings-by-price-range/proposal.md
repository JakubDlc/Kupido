# Proposal

## Why

Issue #30 (`REQ-SRCH-03`) verlangt, dass Benutzer Inserate nach einer minimalen und/oder maximalen Preisspanne eingrenzen können. Der bestehende Suchendpunkt kann derzeit noch keine Preisgrenzen anwenden.

## What Changes

- Ergänzt `GET /api/listings` um die optionalen Query-Parameter `minPrice` und `maxPrice`.
- Wendet angegebene Grenzen inklusiv an; jede Grenze kann einzeln oder zusammen verwendet werden.
- Berechnet Trefferzahl und Paging nach Anwendung des Preisfilters.

Nicht im Scope sind weitere Filter, Frontend-UI, wählbare Sortierung und Änderungen am Datenbankschema.

## Capabilities

### New Capabilities

- `search`: Inserate anhand einer minimalen und/oder maximalen Preisgrenze filtern.

### Modified Capabilities

Keine. Die Such-Capability wird in einer separaten, noch nicht in `main` integrierten Änderung eingeführt.

## Impact

- API: `GET /api/listings` erhält optionale Preisparameter.
- Backend: Such-DTO, Service/Repository und PostgreSQL-Integrationstests.
- Es sind keine Datenbankmigrationen, neuen Abhängigkeiten oder Änderungen an `docker-compose` erforderlich.
