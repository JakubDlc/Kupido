# Proposal

## Why

Issue #36 (`REQ-SRCH-09`) verlangt eine nutzbare Startseite, die Suchergebnisse nicht nur technisch liefert, sondern als Liste mit Filterleiste, Sortierung und Pagination präsentiert.

## What Changes

- Die Startseite lädt Inserate über `GET /api/listings` und zeigt eine responsive Liste.
- Suchfeld, Kategorie-, Orts-, Zustands- und Preisfilter werden als kombinierte Filterleiste angeboten.
- Sortierung und Seitennavigation werden mit den bestehenden API-Parametern verbunden.
- Lade-, Fehler- und Leerzustände werden verständlich dargestellt.

Außerhalb des Scopes liegen neue Backend-Suchparameter, Authentifizierung und Listing-Detailseiten.

## Capabilities

### New Capabilities

- `search`: Startseite mit Inserateliste, Filterleiste, Sortierung und Pagination.

### Modified Capabilities

Keine.

## Impact

- Frontend: Neuer Such-Service oder bestehende API-Integration, Startseite und Angular-Tests.
- API: Verwendung von `GET /api/listings` mit `q`, `category`, `location`, `condition`, `minPrice`, `maxPrice`, `sort`, `page` und `pageSize`.
- Es sind keine Backend-, Datenbank- oder Abhängigkeitsänderungen erforderlich.
