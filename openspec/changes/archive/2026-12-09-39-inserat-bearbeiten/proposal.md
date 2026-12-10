# Proposal

## Warum

Issue #39 setzt REQ-INS-02 um. Ohne Bearbeiten kann ein Verkäufer Fehler im Inserat nicht korrigieren. Den Besitzer (`Listing.SellerId`, Pflicht, FK auf `Users`) liefert seit PR #57 (#55, REQ-INS-01) `main`; dieser Change baut darauf auf.

## Änderungen

- Neuer API-Endpunkt `PUT /api/listings/{id}` aktualisiert ein Inserat und antwortet mit 200 und dem aktualisierten Inserat.
- Die Bearbeitung ist nur für angemeldete Benutzer möglich; ein fremdes Inserat beantwortet die API mit 403 als ProblemDetails und ändert nichts.
- Ein unbekanntes Inserat liefert 404, ungültige Angaben (fehlendes Pflichtfeld, mehr als 5 Bilder) liefern 400 und ändern nichts.
- Besitzer ist `Listing.SellerId` aus #55. Die ursprünglich hier geplante eigene Spalte (`Guid?`, `SetNull`) und Migration `AddListingSeller` entfallen.

Betroffene REQ-IDs: REQ-INS-02 (neu).

## Capabilities

### New Capabilities

### Modified Capabilities

- `listings`: Bearbeiten eines Inserats durch seinen Besitzer (neues Requirement REQ-INS-02).

## Auswirkungen

- `backend/Kupido.Api/`: `UpdateListingRequest`, `ListingUpdateResult`, `IListingRepository.GetByIdAsync`, `IListingService.UpdateAsync`, `ListingsController.UpdateListing`. Keine Schemaänderung.
- `backend/Kupido.Tests/`: neue Integrationstests mit Trait `Req=REQ-INS-02`.
- `docker-compose.yml` bleibt unverändert.

## Außerhalb des Scopes

- Inserat löschen oder als verkauft markieren (REQ-INS-03, #40).
- Detailseite und Angular-Formular zum Bearbeiten (REQ-INS-04, #41); #39 betrifft die API.
- Anlegen und Verkäufer setzen (REQ-INS-01, #55).
- Bilder als Datei-Upload, Bezahlung, Versand.
