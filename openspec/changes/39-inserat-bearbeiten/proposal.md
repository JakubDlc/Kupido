# Proposal

## Warum

Issue #39 setzt REQ-INS-02 um. Inserate gehören bisher niemandem: Mit #38 wurde das Anlegen ohne Besitzer umgesetzt, `SellerId` wurde dort ausdrücklich auf REQ-INS-02 vertagt. Ohne Besitzer kann niemand sein Inserat bearbeiten, und fremde Inserate lassen sich nicht abweisen.

## Änderungen

- Neuer API-Endpunkt `PUT /api/listings/{id}` aktualisiert ein Inserat und antwortet mit 200 und dem aktualisierten Inserat.
- Die Bearbeitung ist nur für angemeldete Benutzer möglich; ein fremdes Inserat beantwortet die API mit 403 als ProblemDetails und ändert nichts.
- Ein unbekanntes Inserat liefert 404, ungültige Angaben (fehlendes Pflichtfeld, mehr als 5 Bilder) liefern 400 und ändern nichts.
- Beim Anlegen durch einen angemeldeten Benutzer wird dieser als Besitzer (`Listing.SellerId`) gespeichert; die neue Migration `AddListingSeller` ergänzt Spalte, Fremdschlüssel und Index.

Betroffene REQ-IDs: REQ-INS-02 (neu).

## Capabilities

### New Capabilities

- `listings`: Bearbeiten eines Inserats durch seinen Besitzer.

### Modified Capabilities

## Auswirkungen

- `backend/Kupido.Api/`: `Listing.SellerId`, EF-Konfiguration, Migration `AddListingSeller`, `UpdateListingRequest`, `IListingService.UpdateAsync`, `ListingsController.UpdateListing`.
- `backend/Kupido.Tests/`: neue Integrationstests mit Trait `Req=REQ-INS-02`.
- `docker-compose.yml` bleibt unverändert; die Migration wird beim Start der API angewendet.

## Außerhalb des Scopes

- Inserat löschen oder als verkauft markieren (REQ-INS-03, #40).
- Detailseite und Angular-Formular zum Bearbeiten (REQ-INS-04, #41); #39 betrifft die API.
- Anlegen ohne Login weiterhin erlaubt (bestehendes REQ-INS-01-Verhalten); solche Inserate haben keinen Besitzer und können von niemandem bearbeitet werden.
- Bilder als Datei-Upload, Bezahlung, Versand.
