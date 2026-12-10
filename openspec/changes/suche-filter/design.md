# Design

## Context

Siehe [proposal.md](./proposal.md) für Anlass und Umfang sowie [search spec](./specs/search/spec.md) für den API-Vertrag. `ListingsController`, `ListingService` und `ListingRepository` existieren bereits; `POST /api/listings` ist der vorhandene Endpunkt. `Listing` enthält `CreatedAt` und `Id`. Integrationstests verwenden `KupidoApiFactory` mit PostgreSQL via Testcontainers.

## Goals / Non-Goals

**Goals:**
- Der Suchendpunkt wird als `GET /api/listings` am bestehenden Listings-Controller ergänzt; eine zweite deutsche Alias-Route wird nicht angelegt.
- Ungültige Paging-Werte werden erkennbar abgewiesen, statt stillschweigend verändert zu werden.

**Non-Goals:**
- Weitere Filter, auswählbare Sortiermodi, UI oder Datenbankschemaänderungen.

## Decisions

- `q`, `page` und `pageSize` sind Query-Parameter. Die Paging-Standardwerte sind 1 und 20; `pageSize` ist auf 1 bis 50 begrenzt. ASP.NET-Core-Model-Validation weist ungültige Werte mit HTTP 400 zurück.
- Ungültige Werte führen zu HTTP 400 mit einem Validierungsfehler gemäß Projektkonvention. Werte zu begrenzen („clamping“) würde fehlerhafte Eingaben verbergen und wird verworfen.
- Die Suche erfolgt auf Titel und Beschreibung ohne Beachtung der Groß-/Kleinschreibung. Die Repository-Abfrage bleibt als `IQueryable` bis zu `CountAsync`, `Skip` und `Take`; `EF.Functions.ILike` nutzt das vorhandene PostgreSQL-Providerpaket.
- Die Ergebnisse werden nach `CreatedAt` absteigend und `Id` aufsteigend sortiert. Das macht Seitengrenzen reproduzierbar, ohne auswählbare Sortiermodi einzuführen.
- Die Antwort enthält die in der Spec genannten Paging-Metadaten. Eine Datenbankmigration ist dafür nicht vorgesehen.
- Integrationstests erben von `IntegrationTest` und laufen gegen das vorhandene PostgreSQL-Testcontainers-Setup, damit `ILike` und Paging im echten Provider validiert werden.

## Risks / Trade-offs

- [Risiko] PostgreSQL-spezifische `ILike`-Abfragen funktionieren nicht mit dem EF-InMemory-Provider → Die Search-Integrationstests verwenden `KupidoApiFactory` und PostgreSQL.
- [Risiko] Große Datenmengen könnten vor dem Paging geladen werden → Filter, Count und Paging bleiben als Provider-abfragbare EF-Core-Query komponiert.

## Migration Plan

Keine Datenbankmigration oder Compose-Änderung erwartet. Die API-Vertrags- und PostgreSQL-Integrationstests sind nach der Umsetzung auszuführen.

## Open Questions

Keine für den hier festgelegten Umfang. Wählbare Sortieroptionen bleiben außerhalb dieses Changes.
