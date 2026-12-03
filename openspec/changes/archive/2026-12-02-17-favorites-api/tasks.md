# Tasks

## 1. Datenmodell

- [x] 1.1 Entität `Favorite` mit Primärschlüssel `(UserId, ListingId)` und Cascade-FKs anlegen, Migration `AddFavorites` erzeugen; `dotnet build backend` ist grün und die Migration läuft in der Testdatenbank

## 2. Merken und Entfernen

- [x] 2.1 Integrationstests mit `[Trait("Req", "REQ-FAV-01")]` schreiben: hinzufügen → 204 und in Liste, doppelt hinzufügen → 204 und genau einmal, nicht existierendes Inserat → 404, entfernen → 204 und nicht mehr in Liste, Favorit von B bleibt erhalten, entfernen von nicht existierendem Inserat → 404; Tests schlagen zunächst fehl
- [x] 2.2 `IFavoriteRepository`, `IFavoriteService` und `PUT`/`DELETE /api/favorites/{listingId}` umsetzen; Tests aus 2.1 sind grün
- [x] 2.3 Unit-Tests für `FavoriteService` (Idempotenz, 404-Pfad) mit `[Trait("Req", "REQ-FAV-01")]`; Service-Abdeckung ≥ 70 %

## 3. Liste abrufen

- [x] 3.1 Integrationstests mit `[Trait("Req", "REQ-FAV-01")]` schreiben: nur eigene Favoriten, Paging `page=2&pageSize=2` bei 3 Einträgen; Tests schlagen zunächst fehl
- [x] 3.2 `GET /api/favorites?page&pageSize` mit `FavoriteDto` und `PagedResult` umsetzen; Tests aus 3.1 sind grün

## 4. Zugriffsschutz

- [x] 4.1 Integrationstests mit `[Trait("Req", "REQ-FAV-01")]`: alle drei Endpunkte liefern ohne Login 401; `[Authorize]` am Controller sicherstellen; Tests sind grün

## 5. Abschluss

- [x] 5.1 `docker compose up` startet, `dotnet build backend` und `dotnet test backend` sind grün, `dotnet test backend --filter "Req=REQ-FAV-01"` deckt jedes Scenario ab
  - Hinweis: `docker compose up --build` scheiterte lokal am DNS im Docker-Build (`api.nuget.org` nicht erreichbar). Ersatzweise API mit `dotnet run` gegen PostgreSQL 17.12 gestartet: Migrationen inkl. `AddFavorites` beim Start angewendet, PUT/GET/404 mit echtem JWT geprüft.
