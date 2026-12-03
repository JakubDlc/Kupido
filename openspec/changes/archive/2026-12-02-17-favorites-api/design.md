# Design

## Context

Auf `main` gibt es noch kein Backend. Benötigt werden die User-Entität und die JWT-Authentifizierung aus #12 sowie die Listing-Entität des Inserate-Moduls. Schichten laut AGENTS.md: Controller → Service → Repository, nach außen nur DTOs, Fehler als ProblemDetails.

## Goals / Non-Goals

**Goals:**
- Schlanke, idempotente API, die der Merken-Button (AP 6.2b) direkt nutzen kann.

**Non-Goals:**
- Keine Anzeige „ist gemerkt“ in Inserat-Listen anderer Module; das kann 6.2b über die Favoritenliste lösen oder später ergänzt werden.

## Decisions

### Endpunkte
| Methode | Route | Erfolg | Fehler |
|---|---|---|---|
| `PUT` | `/api/favorites/{listingId}` | 204 | 401, 404 |
| `DELETE` | `/api/favorites/{listingId}` | 204 | 401, 404 |
| `GET` | `/api/favorites?page=1&pageSize=20` | 200 `PagedResult<FavoriteDto>` | 401, 400 bei ungültigem Paging |

- `PUT` statt `POST`, weil das Hinzufügen idempotent ist (Entscheidung im Spec-Gespräch).
- `DELETE` auf ein existierendes, aber nicht gemerktes Inserat liefert ebenfalls 204 (idempotent); 404 nur, wenn das Inserat nicht existiert.
- Der Benutzer kommt ausschließlich aus dem `NameIdentifier`-Claim, nie aus Route oder Body. Damit kann niemand fremde Favoriten ändern.

### DTOs
- `FavoriteDto { ListingId, Title, Price, ThumbnailUrl?, FavoritedAt }` – Felder des Inserats werden aus der Listing-Entität gelesen; existiert im Inserate-Modul ein `ListingSummaryDto`, wird dieses eingebettet statt eigene Felder zu duplizieren.
- `PagedResult<T> { Items, Page, PageSize, TotalCount }` – wird mit den anderen Teams geteilt, falls es schon existiert.
- Sortierung: zuletzt gemerkt zuerst (`FavoritedAt` absteigend).

### Datenmodell
Entität `Favorite { UserId, ListingId, CreatedAt }`, zusammengesetzter Primärschlüssel `(UserId, ListingId)` → Eindeutigkeit auf Datenbankebene. FK auf `Users` und `Listings` mit `ON DELETE CASCADE`. Migration `AddFavorites`.
Gleichzeitige doppelte `PUT`s: Unique-Verletzung wird im Repository abgefangen und als Erfolg behandelt.

### Schichten
`FavoritesController` → `IFavoriteService` (prüft Inserat-Existenz, Idempotenz) → `IFavoriteRepository` (EF Core). Existenzprüfung des Inserats über das Listing-Repository des Inserate-Moduls bzw. eine Lese-Abfrage auf `Listings`.

## API / Datenbank / Compose

- Endpunkte siehe Tabelle, Entität `Favorite`, Migration `AddFavorites`.
- Keine Änderung an `docker-compose.yml`.

## Risks / Trade-offs

- [Listing-Entität existiert noch nicht] → Umsetzung erst, wenn das Inserate-Modul die Entität auf `main` hat; sonst blockiert.
- [Gelöschte Inserate] → Cascade entfernt die Favoriten; ein „Inserat nicht mehr verfügbar“-Hinweis ist nicht im Scope.
