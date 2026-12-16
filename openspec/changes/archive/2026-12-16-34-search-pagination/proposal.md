# Proposal

## Why

Issue #34 (`REQ-SRCH-07`) verlangt, dass Suchergebnisse nachvollziehbar seitenweise geliefert werden. Der Suchendpunkt enthält bereits grundlegendes Paging; ein eigener Vertrag und REQ-markierte Tests stellen sicher, dass Grenzen, Metadaten und kombinierte Filter korrekt zusammenarbeiten.

## What Changes

- Definiert Standardwerte, zulässige Grenzen und Antwortmetadaten für `page` und `pageSize`.
- Ergänzt REQ-markierte Integrationstests für gültige und ungültige Paging-Werte sowie Paging nach Anwendung kombinierter Suchfilter.
- Korrigiert API-Verhalten nur, falls die Tests eine Abweichung vom Vertrag finden.

Außerhalb des Scopes liegen Cursor-Paging, Änderungen am Seitenlimit, Frontend-Pagination und neue Suchfilter.

## Capabilities

### New Capabilities

- `search`: Suchergebnisse seitenweise mit konsistenten Metadaten liefern.

### Modified Capabilities

Keine. Die Such-Capability wird in einer separaten Änderung eingeführt und ist noch nicht in `openspec/specs/` vorhanden.

## Impact

- API: `GET /api/listings` und seine `page`-/`pageSize`-Queryparameter sowie Paging-Metadaten.
- Backend: Such-DTO, Suchantwort und PostgreSQL-Integrationstests; bestehende Implementierung wird gegen den expliziten REQ-SRCH-07-Vertrag abgesichert.
- Es sind keine Datenbankmigrationen, neuen Abhängigkeiten oder Änderungen an `docker-compose` erforderlich.
