# Proposal

## Warum

Issue #40 setzt REQ-INS-03 um. Ohne Löschen bleibt ein falsch eingestelltes Inserat dauerhaft sichtbar, und ohne „verkauft" können Verkäufer ein erfolgreich verkauftes Inserat nicht kennzeichnen. Besitzer (`Listing.SellerId`, Pflicht, FK auf `Users`) und die Besitzerprüfung aus REQ-INS-02 sind auf `main` vorhanden; dieser Change baut darauf auf.

## Änderungen

- Neuer API-Endpunkt `DELETE /api/listings/{id}` löscht ein Inserat und antwortet mit 204.
- Neuer API-Endpunkt `POST /api/listings/{id}/sold` markiert ein Inserat als verkauft und antwortet mit 200 und dem aktualisierten Inserat (`isSold: true`).
- Beide Endpunkte sind nur für angemeldete Benutzer und nur für den Besitzer erlaubt: fremdes Inserat → 403 als ProblemDetails und keine Änderung, unbekanntes Inserat → 404 als ProblemDetails, ohne Anmeldung → 401.
- Löschen entfernt die Zeile aus `Listings`; damit kann keine Suche das Inserat mehr liefern. Favoriten auf das Inserat werden per Fremdschlüssel (`ON DELETE CASCADE`) mitgelöscht.
- Verkaufte Inserate bleiben gespeichert und bearbeitbar; neu ist die Spalte `Listings.IsSold` (Standard `false`).

Betroffene REQ-IDs: REQ-INS-03 (neu).

## Capabilities

### New Capabilities

### Modified Capabilities

- `listings`: Löschen eines Inserats und Markieren als verkauft durch seinen Besitzer (neues Requirement REQ-INS-03).

## Auswirkungen

- `backend/Kupido.Api/`: Spalte `Listing.IsSold` mit Migration `AddListingSold`, `ListingDeleteResult`, `IListingRepository.Remove`, `IListingService.DeleteAsync`/`MarkAsSoldAsync`, `ListingsController.DeleteListing`/`MarkListingAsSold`, `ListingDto.IsSold`.
- `backend/Kupido.Tests/`: neue Integrationstests mit Trait `Req=REQ-INS-03`.
- `docker-compose.yml` und Frontend bleiben unverändert.

## Außerhalb des Scopes

- Angular-Oberfläche zum Löschen/Verkauft-Markieren (REQ-INS-04, #41 ff.); #40 betrifft die API.
- Suche und Filter (REQ-SRCH-01 bis REQ-SRCH-10): Es gibt noch keinen Such-Endpunkt. Da Löschen die Zeile physisch entfernt, kann jede spätere Suche das Inserat nicht mehr finden.
- Wiederherstellen gelöschter Inserate, Archiv/Soft-Delete, Bearbeiten (REQ-INS-02), Bilder-Upload, Bezahlung, Versand.
