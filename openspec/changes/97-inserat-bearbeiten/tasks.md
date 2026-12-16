# Tasks

## 1. Tests

- [x] 1.1 Angular-Tests mit `it('REQ-INS-05: ...')` für Vorschau und Entfernen sowie die Browser-Prüfung (6. Bild, > 5 MB, falscher Typ → Meldung, kein Upload) schreiben; Tests schlagen zunächst fehl
- [x] 1.2 Angular-Tests für erfolgreichen Upload mit Navigation zur Detailseite, Busy-Zustand/Fokus und Serverfehler (400/403) mit erhaltenen Eingaben schreiben
- [x] 1.3 Playwright-Test `e2e/listing-create.spec.ts` um einen Bild-Upload erweitern

## 2. Implementierung

- [x] 2.1 `ListingService.uploadImage` für `POST /api/listings/{id}/images` (multipart, Feld `file`) ergänzen
- [x] 2.2 `ListingCreatePage` um Dateiauswahl, Vorschau, Entfernen, Client-Prüfung und Upload-Ablauf erweitern; Template anpassen; Tests aus 1.1 und 1.2 sind grün

## 3. Abschluss

- [x] 3.1 `npm test -- --watch=false` und `npm run build` im Frontend sind grün
- [x] 3.2 Bestehende Tests zu REQ-INS-01/REQ-UI-01 bleiben grün; Backend-Tests unverändert grün
- [x] 3.3 `docker compose config --quiet` ist grün und die App bleibt mit `docker compose up` lauffähig
