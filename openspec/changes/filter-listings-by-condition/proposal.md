# Proposal

## Why

Issue #32 (`REQ-SRCH-05`) verlangt, dass Benutzer Inserate nach ihrem Zustand filtern können. Der bestehende Suchendpunkt kann derzeit noch keine Zustandseinschränkung anwenden.

## What Changes

- Ergänzt `GET /api/listings` um den optionalen Query-Parameter `condition`.
- Filtert nach exakt übereinstimmendem Zustand ohne Beachtung der Groß-/Kleinschreibung.
- Wendet den Zustandsfilter zusammen mit den anderen Suchkriterien vor Count und Paging an.

Nicht im Scope sind Zustandsverwaltung, Frontend-UI, neue Datenbankwerte und Änderungen am Datenbankschema.

## Capabilities

### New Capabilities

- `search`: Inserate anhand ihres Zustands filtern.

### Modified Capabilities

Keine. Die Such-Capability wird in einer separaten, noch nicht in `main` integrierten Änderung eingeführt.

## Impact

- API: `GET /api/listings` erhält den optionalen Parameter `condition`.
- Backend: Such-DTO, Service/Repository und PostgreSQL-Integrationstests.
- Es sind keine Datenbankmigrationen, neuen Abhängigkeiten oder Änderungen an `docker-compose` erforderlich.
