# Proposal

## Why

Issue #29 (`REQ-SRCH-02`) verlangt, dass Benutzer Inserate nach Kategorie filtern können. Der bestehende Suchendpunkt unterstützt bereits Suchbegriffe und Paging, aber noch keinen Kategorieparameter.

## What Changes

- Ergänzt den Suchendpunkt `GET /api/listings` um den optionalen Query-Parameter `category`.
- Filtert bei gesetzter Kategorie auf exakte Kategorieübereinstimmung ohne Beachtung der Groß-/Kleinschreibung.
- Kombiniert den Kategorie-Filter mit einem optionalen Suchbegriff; Paging und Sortierung bleiben unverändert.

Nicht im Scope sind weitere Filter, Kategorien-Verwaltung, Frontend-UI und Änderungen am Datenbankschema.

## Capabilities

### New Capabilities

- `search`: Inserate anhand ihrer Kategorie filtern.

### Modified Capabilities

Keine. Die Suchfunktion wird in einem separaten, noch nicht in `main` integrierten Change eingeführt.

## Impact

- API: `GET /api/listings` erhält den optionalen Parameter `category`.
- Backend: Such-DTO, Service/Repository und PostgreSQL-Integrationstests.
- Es sind keine Datenbankmigrationen, neuen Abhängigkeiten oder Änderungen an `docker-compose` erforderlich.
