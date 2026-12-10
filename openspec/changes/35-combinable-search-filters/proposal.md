# Proposal

## Why

Issue #35 (`REQ-SRCH-08`) verlangt, dass Suchkriterien nicht isoliert bleiben, sondern gemeinsam präzise Ergebnisse liefern. Ein expliziter Vertrag und gezielte Integrationstests stellen sicher, dass alle aktiven Filter als gemeinsame Einschränkungen ausgewertet werden.

## What Changes

- Definiert die gemeinsame Anwendung von Suchbegriff, Kategorie, Ort, Zustand und Preisgrenzen am Listings-Suchendpunkt.
- Ergänzt REQ-markierte Integrationstests für die gemeinsame Filterung und dafür, dass Trefferzahl und Paging nur die vollständig passenden Inserate berücksichtigen.
- Korrigiert die Suchabfrage nur, falls die Tests eine Abweichung vom Vertrag finden.

Außerhalb des Scopes liegen neue Filter, eine Filter-UI und Sortierverhalten.

## Capabilities

### New Capabilities

- `search`: Mehrere Suchfilter gemeinsam auf Inserate anwenden.

### Modified Capabilities

Keine. Die Such-Capability wird in einer separaten Änderung eingeführt und ist noch nicht in `openspec/specs/` vorhanden.

## Impact

- API: `GET /api/listings` mit den bestehenden Filtern `q`, `category`, `location`, `condition`, `minPrice` und `maxPrice`.
- Backend: Suchabfrage und PostgreSQL-Integrationstests für kombinierte Filter.
- Es sind keine Datenbankmigrationen, neuen Abhängigkeiten oder Änderungen an `docker-compose` erforderlich.
