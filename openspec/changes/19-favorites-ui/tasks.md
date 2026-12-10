# Tasks

## 1. Service

- [x] 1.1 Tests `it('REQ-FAV-01: ...')` für `FavoritesService` schreiben (Laden der IDs, merken, entfernen, Rollback bei Fehler; HTTP gemockt); Tests schlagen zunächst fehl
- [x] 1.2 `FavoritesService` umsetzen; Tests aus 1.1 sind grün

## 2. Merken-Button

- [x] 2.1 Tests `it('REQ-FAV-01: ...')` für den Button: Umschalten in beide Richtungen, Weiterleitung zu `/login` ohne Login, Fehlermeldung und alter Zustand bei API-Fehler; Tests schlagen zunächst fehl
- [x] 2.2 `FavoriteButton` umsetzen; Tests aus 2.1 sind grün
- [x] 2.3 Button in die Detailseite (`features/listings/listing-detail-page`) einbinden; vorhandene Tests der Detailseite bleiben grün. Die Inserat-Karte der Startseite folgt in #75 (nicht Teil dieses Change)

## 3. Seite Merkliste

- [ ] 3.1 Tests `it('REQ-FAV-01: ...')` für die Seite: Liste mit Links, Entfernen, Leer-Hinweis, Guard leitet ohne Login zu `/login`; Tests schlagen zunächst fehl
- [ ] 3.2 `FavoritesPage` umsetzen, Platzhalter der Route `favorites` ersetzen, Auth-Guard setzen; Tests aus 3.1 sind grün

## 4. Abschluss

- [ ] 4.1 `docker compose up` startet, Merken und Merkliste funktionieren im Browser; `npm test -- --watch=false` und `dotnet test backend` sind grün
