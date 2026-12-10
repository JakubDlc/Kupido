# Design

## Context

Auf `main` gibt es das Angular-Gerüst (#3) mit Lazy-Routen und einem Platzhalter für `favorites` (bereits mit `authGuard`), den REST-Client `ApiClient` mit zentraler Fehlerbehandlung und `NotificationService` (#5), das Design-System `shared/ui.ts` (#4), Login-Zustand `AuthService.signedIn` und `authGuard` (#12) sowie die Detailseite `features/listings/listing-detail-page` (#41). Die API kommt aus #17: `PUT`/`DELETE /api/favorites/{listingId}` (204, 404 bei unbekanntem Inserat), `GET /api/favorites?page&pageSize` (`pageSize` höchstens 100) liefert `{ items: FavoriteDto[], page, pageSize, totalCount }` mit `FavoriteDto { listingId, title, price, thumbnailUrl, favoritedAt }`.

## Goals / Non-Goals

**Goals:**
- Ein wiederverwendbarer Button, den andere Seiten nur einbinden müssen.

**Non-Goals:**
- Kein globaler State-Store (NgRx o. Ä.).
- Einbindung in die Inserat-Karte der Startseite (→ #75).

## Decisions

### Struktur
```
features/favorites/
  favorites.models.ts         FavoriteItem, FavoritePage
  favorites.service.ts        HTTP-Aufrufe + Signal-Set gemerkter IDs
  favorite-button.ts          <app-favorite-button [listingId]>
  favorites-page.ts           Route /favorites
```
API-Aufrufe nur im Service (AGENTS.md). Der Service nutzt `ApiClient` aus #5. Selektor-Präfix `app-` wie bei den übrigen Feature-Komponenten.

### Zustand „gemerkt“
`FavoritesService` lädt beim ersten Bedarf (Button wird für einen eingeloggten Benutzer angezeigt) die IDs aller gemerkten Inserate und hält sie in einem `signal<ReadonlySet<string>>`. Da die API höchstens `pageSize=100` erlaubt, werden die Seiten nacheinander mit `pageSize=100` geladen, bis `totalCount` erreicht ist. Beim Logout wird das Set geleert. Der Button liest daraus.
- Alternative: Backend liefert `isFavorite` in jedem Inserat. Verworfen, weil das die Inserate-API ändern würde (fremdes Feature).
- Optimistisches Umschalten mit Rollback bei Fehler (Scenario „Fehler beim Merken“).

### Fehlermeldungen
Aufrufe laufen mit `notifyOnError: false`; der Service zeigt eine eigene, verständliche Meldung über `NotificationService` (z. B. „Das Inserat konnte nicht gemerkt werden. Bitte versuche es erneut.“), statt der allgemeinen Meldung des Clients (REQ-UI-02).

### Login-Bezug
Der Button prüft `AuthService.signedIn()`; ohne Login `router.navigate(['/login'], { queryParams: { returnUrl: router.url } })`. Die Route `favorites` behält den `authGuard` aus #12.

### Merkliste
Liste mit Paging (`pageSize` 20, `ui-pagination`, Seitenzahl aus `totalCount`), Leer-Zustand (`ui-empty`), Entfernen-Button. `ui-listing-card` braucht Ort und Zustand, die `FavoriteDto` nicht liefert; deshalb eine schlichte Zeile mit Vorschaubild, Titel (Link zur Detailseite) und Preis. Nach dem Entfernen wird die aktuelle Seite neu geladen; ist sie danach leer, wird die vorherige Seite geladen.

## API / Datenbank / Compose

Keine neuen Endpunkte, keine Entitäten. Keine Änderung an `docker-compose.yml`.

## Risks / Trade-offs

- [Inserat-Karte der Startseite ist in einen Link gewickelt] → Einbindung des Buttons in #75 mit Umbau der Karte.
- [Große Merklisten] → ID-Abfrage seitenweise mit `pageSize=100` reicht für den Schulprojekt-Umfang.
