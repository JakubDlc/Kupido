# Proposal

## Warum

Issue #73 (REQ-INS-01, AP 4.1). Die API aus #38 legt Inserate an und ist durch 14 Integrationstests abgedeckt, aber es gibt keine Oberfläche dafür: `/listings/create` ist noch ein Platzhalter, `ListingService` kennt nur `getById`. Anlegen ist damit nur per API möglich, obwohl Header, Startseite und „Meine Inserate“ auf das Formular verlinken.

## Änderungen

- Neue Angular-Seite unter `/listings/create` mit Formular für Titel, Beschreibung, Preis, Kategorie, Ort und Zustand sowie optional bis zu fünf Bild-URLs.
- Absenden ruft `POST /api/listings` über `ListingService.create` auf; nach 201 wird die Detailseite des neuen Inserats geöffnet.
- Client-Validierung entspricht den Serverregeln aus `CreateListingRequest`; eine 400-Antwort markiert die betroffenen Felder und zeigt eine verständliche Meldung (REQ-UI-02).
- Die Route bleibt durch den bestehenden `authGuard` geschützt.
- Kategorie und Zustand bleiben Freitextfelder, weil im Projekt keine zentrale Werteliste existiert (Suche und Startseite behandeln beide ebenfalls als Freitext).

Betroffene REQ-IDs: REQ-INS-01 (erweitert um die Oberfläche).

## Capabilities

### New Capabilities

### Modified Capabilities

- `listings`: Inserate zusätzlich über ein Formular in der App anlegen.

## Auswirkungen

- `frontend/src/app/features/listings/`: neue Seite `listing-create-page` samt Test, `ListingService.create`, Modell `CreateListing`.
- `frontend/src/app/app.routes.ts`: Platzhalter `listings/create` wird durch die neue Seite ersetzt.
- Keine Änderungen an Backend, Datenbank, Migrationen oder `docker-compose.yml`.

## Außerhalb des Scopes

- Bearbeiten (`/listings/:id/edit`) und Löschen von Inseraten.
- Bild-Upload mit Dateispeicher: Bilder werden wie in #38 als URLs übergeben.
- Eine zentrale Kategorien-/Zustandsliste für Formular und Suche.
