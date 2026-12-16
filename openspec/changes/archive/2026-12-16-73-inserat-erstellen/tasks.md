# Tasks

## 1. Tests

- [x] 1.1 Angular-Tests mit `REQ-INS-01` im Testnamen schreiben: gültiges Formular sendet die Werte und öffnet die Detailseite; ungültiges Formular sendet nichts und zeigt Feldmeldungen; 400 der API markiert Feld und zeigt Meldung; höchstens fünf Bild-URLs; Tests schlagen zunächst fehl

## 2. Implementierung

- [x] 2.1 `CreateListing`-Modell und `ListingService.create`
- [x] 2.2 `ListingCreatePage` mit Reactive Form, Bild-Array, Client-Validierung und Fehlerabbildung
- [x] 2.3 Route `listings/create` vom Platzhalter auf die neue Seite umstellen (weiterhin mit `authGuard`); Tests aus 1.1 sind grün

## 3. Abschluss

- [x] 3.1 `npm test -- --watch=false` und `npm run build` im Frontend sind grün
- [x] 3.2 Playwright-Shell-Tests laufen weiterhin grün
