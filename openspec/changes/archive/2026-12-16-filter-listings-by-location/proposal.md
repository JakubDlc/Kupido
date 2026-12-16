# Proposal

## Why

Issue #31 (`REQ-SRCH-04`) verlangt, dass Benutzer Inserate nach ihrem Ort filtern können. Der bestehende Suchendpunkt kann derzeit noch keine Ortseinschränkung anwenden.

## What Changes

- Ergänzt `GET /api/listings` um den optionalen Query-Parameter `location`.
- Findet Orte case-insensitive innerhalb des gespeicherten Ortswerts, damit auch Teilangaben Treffer liefern.
- Wendet den Ortsfilter zusammen mit den anderen Suchkriterien vor Count und Paging an.

Nicht im Scope sind Geocoding, Radius-/Umkreissuche, Ortsverwaltung, Frontend-UI und Änderungen am Datenbankschema.

## Capabilities

### New Capabilities

- `search`: Inserate anhand des Ortswerts filtern.

### Modified Capabilities

Keine. Die Such-Capability wird in einer separaten, noch nicht in `main` integrierten Änderung eingeführt.

## Impact

- API: `GET /api/listings` erhält den optionalen Parameter `location`.
- Backend: Such-DTO, Service/Repository und PostgreSQL-Integrationstests.
- Es sind keine Datenbankmigrationen, neuen Abhängigkeiten oder Änderungen an `docker-compose` erforderlich.
