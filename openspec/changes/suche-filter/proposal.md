# Proposal

## Why

GitHub-Issue #26 (`REQ-SRCH-1`) verlangt die Suche nach Inseraten anhand eines Suchbegriffs in Titel und Beschreibung. Der bestehende API-Vertrag enthält bisher nur `POST /api/listings`; dieser Change ergänzt die Suche mit Paging und eindeutigen Standardwerten.

## What Changes

- Ergänzt `GET /api/listings` mit den Query-Parametern `q`, `page` und `pageSize`, konsistent mit der englischen Route des bestehenden Endpunkts.
- Legt die Standardwerte `page=1` und `pageSize=20` sowie die maximale Seitengröße von 50 fest.
- Liefert Ergebnisse standardmäßig nach Erstellungszeit absteigend, mit der Inserat-ID als Tie-Breaker, damit Paging deterministisch ist.
- Beschreibt die Suche in Titel und Beschreibung ohne Beachtung der Groß-/Kleinschreibung und die Validierung ungültiger Paging-Werte.
- Verwendet die kanonische Anforderungs-ID `REQ-SEARCH-001`; sie bildet Issue #26 (`REQ-SRCH-1`) ab. Paging-Anteile berücksichtigen die vom Auftrag angegebene teilweise Zuordnung zu `REQ-SRCH-7`, AC-7 und AC-8.

Außerhalb des Scopes liegen weitere Filter, wählbare Sortieroptionen, UI, Tippfehler-Toleranz und Suchhistorie. Die anderen Issues im Search-Modul werden in eigenen Changes behandelt.

## Capabilities

### New Capabilities

- `search`: Suchanfragen für Inserate einschließlich Suchbegriff, Paging-Standardwerten und Validierung.

### Modified Capabilities

Keine. Im Checkout sind noch keine bestehenden Specs vorhanden.

## Impact

- API-Vertrag: `GET /api/listings`; Antwort mit `items`, `page`, `pageSize`, `totalCount` und `totalPages`.
- Betroffene Schichten: bestehender Listings-Controller, Service und Repository; Backend-Integrationstests verwenden das vorhandene PostgreSQL-Testcontainers-Setup und tragen Trait `REQ-SEARCH-001`.
- Es werden keine Datenbankänderungen, neuen Abhängigkeiten oder Compose-Änderungen erwartet.
- Ungültige Paging-Werte werden gemäß API-Konvention als Validierungsfehler (HTTP 400) abgewiesen.
