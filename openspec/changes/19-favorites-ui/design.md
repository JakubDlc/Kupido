# Design

## Context

Auf `main` gibt es noch kein Frontend. #3 bringt das Angular-Gerüst mit Standalone Components, Lazy-Routen und einem Platzhalter für `favorites`. #5 bringt den REST-Client und die zentrale Fehlerbehandlung. Die API kommt aus #17: `PUT`/`DELETE /api/favorites/{listingId}`, `GET /api/favorites?page&pageSize`.

## Goals / Non-Goals

**Goals:**
- Ein wiederverwendbarer Button, den das Inserate-Modul nur einbinden muss.

**Non-Goals:**
- Kein globaler State-Store (NgRx o. Ä.).

## Decisions

### Struktur
```
features/favorites/
  favorites.service.ts        HTTP-Aufrufe + Signal-Set gemerkter IDs
  favorite-button.ts          <kup-favorite-button [listingId]>
  favorites-page.ts           Route /favorites
```
API-Aufrufe nur im Service (AGENTS.md). Der Service nutzt den Client aus #5.

### Zustand „gemerkt“
`FavoritesService` lädt nach dem Login einmal die IDs der gemerkten Inserate (über `GET /api/favorites` mit großer `pageSize`) und hält sie in einem `signal<Set<string>>`. Der Button liest daraus. Nach `PUT`/`DELETE` wird das Set aktualisiert.
- Alternative: Backend liefert `isFavorite` in jedem Inserat. Verworfen, weil das die Inserate-API ändern würde (fremdes Feature).
- Optimistisches Umschalten mit Rollback bei Fehler (Scenario „Fehler beim Merken“).

### Login-Bezug
Login-Zustand und Guard kommen aus #12. Der Button prüft den Login-Zustand; ohne Login `router.navigate(['/login'], { queryParams: { returnUrl } })`. Die Route `favorites` bekommt den Auth-Guard aus #12.

### Merkliste
Liste mit Paging (`pageSize` 20), Leer-Zustand, Entfernen-Button. Die Darstellung der Einträge nutzt die Inserat-Karte des Inserate-Moduls, falls vorhanden; sonst eine schlichte Zeile mit Titel, Preis, Link.

## API / Datenbank / Compose

Keine neuen Endpunkte, keine Entitäten. Keine Änderung an `docker-compose.yml`.

## Risks / Trade-offs

- [Inserat-Karte/Detailseite existieren noch nicht] → Button ist eigenständig; Einbindung erfolgt, sobald die Komponenten auf `main` sind.
- [Große Merklisten] → ID-Abfrage mit großer `pageSize` reicht für den Schulprojekt-Umfang.
