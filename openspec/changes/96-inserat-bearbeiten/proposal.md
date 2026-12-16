# Proposal

## Warum

Issue #96 setzt REQ-INS-05 (AP 4.2 „Bild-Upload“, Backend-Teil) um. Bisher können Bilder nur als
URL in `Listing.ImageUrls` eingetragen werden (#38, #73); Dateien vom Gerät lassen sich nicht
hochladen. Die Oberfläche folgt in einem separaten Issue.

## Änderungen

- Neuer multipart-Endpunkt `POST /api/listings/{id}/images` lädt ein Bild zu einem Inserat hoch.
- Neuer Endpunkt `DELETE /api/listings/{id}/images/{imageId}` entfernt ein hochgeladenes Bild.
- Nur der Besitzer (`SellerId`) darf Bilder hochladen oder entfernen: fremder Benutzer → 403,
  ohne Login → 401, unbekanntes Inserat → 404 (jeweils als ProblemDetails).
- Erlaubte Formate: JPG, PNG und WebP, geprüft an den Magic Bytes des Inhalts; SVGs werden
  abgelehnt. Maximal 5 MB pro Bild und 5 Bilder pro Inserat; Verstöße liefern 400 als
  ProblemDetails und speichern nichts.
- Dateien werden unter zufälligem Namen (GUID plus erkannte Endung) in einem Docker-Volume
  gespeichert und über die feste URL `/api/images/{dateiname}` ausgeliefert. Die URL landet in
  `ImageUrls`.
- Beim Löschen eines Inserats werden seine verwalteten Bilddateien mitgelöscht.
- Bestehende Inserate mit externen Bild-URLs funktionieren weiter.

Betroffene REQ-IDs: REQ-INS-05 (neu).

## Capabilities

### New Capabilities

### Modified Capabilities

- `listings`: Bild-Upload und Bild-Entfernung für Inserate (neues Requirement REQ-INS-05).

## Auswirkungen

- `backend/Kupido.Api/`: `ImageStorageOptions`, `IImageStorage`/`LocalImageStorage`,
  `ImageContentInspector`, `ListingImageResult`, Erweiterung von `ListingService` und
  `ListingsController`; Auslieferung über Static Files unter `/api/images`.
- `backend/Kupido.Tests/`: neue Integrationstests mit Trait `Req=REQ-INS-05`.
- `docker-compose.yml` und `backend/Dockerfile`: benanntes Volume für den Bildspeicher.
- Keine Schemaänderung; `Listing.ImageUrls` bleibt eine Liste von Strings.

## Außerhalb des Scopes

- Angular-Oberfläche für den Upload (Folge-Issue).
- Änderung der Demo-Fotos (#90-Nachtrag).
- Aufräumen von Dateien, die per `PUT /api/listings/{id}` aus `ImageUrls` entfernt werden.
- Bezahlung, Versand, Virenscan oder Bildbearbeitung.
