# Proposal

## Warum

Issue #41 setzt REQ-INS-04 um. Inserate lassen sich bereits anlegen, bearbeiten, löschen und als verkauft markieren, aber es gibt keinen Weg, ein einzelnes Inserat anzuzeigen: `ListingsController` bietet kein `GET /api/listings/{id}`, und `/listings/:id` ist im Frontend noch ein geschützter Platzhalter. Ohne Detailseite kann ein Besucher Bilder, Beschreibung und Verkäufer eines Inserats nicht ansehen.

Die Anzeige des Verkäufernamens war bisher blockiert, weil `User` kein Namensfeld hatte. Mit REQ-USR-01 (#48, gemergt) speichert `User` jetzt `Name`; dieser Change baut darauf auf.

## Änderungen

- Neuer öffentlicher API-Endpunkt `GET /api/listings/{id}` liefert ein Inserat mit allen Angaben und dem Namen des Verkäufers als `sellerName`.
- Unbekannte Inserate beantwortet die API mit 404 als ProblemDetails; eine Anmeldung ist nicht erforderlich.
- Neue Angular-Detailseite unter `/listings/:id` zeigt Bilder, Titel, Preis, Beschreibung, Kategorie, Ort, Zustand, Einstellungsdatum und Verkäufernamen; sie ist ohne Login aufrufbar.
- Die Route `/listings/create` und `/listings/:id/edit` bleiben unverändert geschützt.

Betroffene REQ-IDs: REQ-INS-04 (neu).

## Capabilities

### New Capabilities

### Modified Capabilities

- `listings`: Ein einzelnes Inserat öffentlich abrufen und anzeigen, einschließlich Verkäufername (neues Requirement REQ-INS-04).

## Auswirkungen

- `backend/Kupido.Api/`: `ListingDetailDto`, `IListingRepository.GetByIdWithSellerAsync`, `IListingService.GetByIdAsync`, `ListingsController.GetListing`.
- `backend/Kupido.Tests/`: neue Integrationstests mit Trait `Req=REQ-INS-04`.
- `frontend/src/app/features/listings/`: neue Detailseite mit Service, Modell und Angular-Test; `app.routes.ts` ersetzt den Platzhalter `listings/:id`.
- Keine Schemaänderung, keine Migration, keine neuen Services oder Umgebungsvariablen in `docker-compose.yml`.

## Außerhalb des Scopes

- Inseratübersicht und Suche (REQ-SRCH), Favoriten, Nachrichten an den Verkäufer von der Detailseite aus.
- Bearbeiten, Löschen oder Verkauft-Markieren von der Detailseite aus (REQ-INS-02/03 bleiben API-only).
- Profilseite des Verkäufers, Bewertungen und Kontaktdaten wie Telefon oder E-Mail.
- Änderungen an Registrierung oder Profilpflege (REQ-AUTH-*, REQ-USR-01).
