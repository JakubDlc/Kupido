# Tasks

## 1. Tests

- [x] 1.1 Integrationstests mit Trait `Req=REQ-INS-05` schreiben: Upload als Besitzer (URL in `imageUrls`, Datei abrufbar, zufälliger Name), PNG/WebP, fremder Benutzer → 403, ohne Login → 401, unbekanntes Inserat → 404, Textdatei als `.jpg`, SVG, > 5 MB, sechstes Bild → 400 ohne gespeicherte Datei, bestehende Bild-URL bleibt erhalten; Tests schlagen zunächst fehl
- [x] 1.2 Integrationstests für Entfernen eines Bildes (Besitzer, 403, 401, 404) und Löschen des Inserats inkl. Dateien (sowie 409 lässt Dateien bestehen) schreiben

## 2. Implementierung

- [x] 2.1 `ImageContentInspector` für Magic-Byte-Prüfung (JPG, PNG, WebP) und `LocalImageStorage` für GUID-Dateinamen umsetzen
- [x] 2.2 `ImageStorageOptions` und Registrierung in `Program.cs` inkl. Auslieferung unter `/api/images` ergänzen
- [x] 2.3 `ListingService` um `UploadImageAsync` und `DeleteImageAsync` erweitern; beim Löschen eines Inserats Dateien entfernen
- [x] 2.4 `ListingsController` um `POST /api/listings/{id}/images` und `DELETE /api/listings/{id}/images/{imageId}` ergänzen; Tests aus 1.1 und 1.2 sind grün
- [x] 2.5 `backend/Dockerfile` und `docker-compose.yml` um das Bild-Volume ergänzen

## 3. Abschluss

- [x] 3.1 `dotnet build backend` und `dotnet test backend` sind grün
- [x] 3.2 `docker compose config --quiet` und Build sind grün
