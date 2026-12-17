# Proposal

## Warum

Issue #104 setzt den fehlenden Oberflächen-Teil von REQ-INS-02 um. Die API kann ein Inserat
bereits bearbeiten (`PUT /api/listings/{id}` aus #39), aber `/listings/:id/edit` ist noch
eine Platzhalter-Seite und von „Meine Inserate“ gibt es keinen Einstieg.

## Änderungen

- `/listings/:id/edit` wird eine echte Bearbeiten-Seite für das eigene Inserat.
- `ListingService.update` ruft `PUT /api/listings/{id}` auf.
- „Meine Inserate“ bekommt pro Inserat einen Link „Bearbeiten“.
- Das Formular lädt die Werte des Inserats, prüft dieselben Regeln wie beim Anlegen und
  zeigt API-Fehler (400/401/403/404) verständlich an.
- Fremde Inserate werden nicht bearbeitet: Die Seite prüft die Besitzer-ID und der Server
  lehnt mit 403 ab.
- Nach dem Speichern erscheint die Detailseite mit der Erfolgsmeldung „Inserat gespeichert.“.

Betroffene REQ-IDs: REQ-INS-02 (Oberfläche ergänzt).

## Capabilities

### New Capabilities

### Modified Capabilities

- `listings`: Bearbeiten-Formular, Service-Aufruf, Einstieg über „Meine Inserate“ und
  Fehlerbehandlung (REQ-INS-02).

## Auswirkungen

- `frontend/src/app/features/listings/listing-edit-page.ts` und `.html`: neue Bearbeiten-Seite.
- `frontend/src/app/features/listings/listing-edit-page.spec.ts`: Angular-Tests mit `REQ-INS-02`.
- `frontend/src/app/features/listings/listing.service.ts`: `update`.
- `frontend/src/app/features/listings/listing.models.ts`: `UpdateListing`.
- `frontend/src/app/app.routes.ts`: Route ersetzt den Platzhalter.
- `frontend/src/app/features/profile/my-listings-page.html`, `.css`, `.spec.ts`: Link zum Bearbeiten.
- Keine Backend-Änderung, keine Datenbankmigration, keine docker-compose-Änderung.

## Außerhalb des Scopes

- Bild-Upload oder Bilder entfernen auf der Bearbeiten-Seite (#96/#97; die Seite bearbeitet
  nur die bestehenden Bild-URLs).
- Löschen oder „verkauft“ markieren (eigene Issues).
