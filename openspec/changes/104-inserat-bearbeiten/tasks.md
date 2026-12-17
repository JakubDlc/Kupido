# Tasks

## 1. Tests

- [x] 1.1 Angular-Tests mit `it('REQ-INS-02: ...')` für Laden/Befüllen, Speichern, fremdes Inserat, Validierung, 400-Feldfehler, 401/403/404, 404 beim Laden, Bild-Limit und Busy-Zustand schreiben; Tests schlagen zunächst fehl
- [x] 1.2 Test für den Bearbeiten-Link auf „Meine Inserate“ ergänzen

## 2. Implementierung

- [x] 2.1 `ListingService.update` für `PUT /api/listings/{id}` und `UpdateListing` ergänzen
- [x] 2.2 `ListingEditPage` mit Template, Besitzerprüfung, Validierung und Fehlerbehandlung erstellen
- [x] 2.3 Route `listings/:id/edit` auf `ListingEditPage` umstellen und Platzhalter-Helfer entfernen
- [x] 2.4 Link „Bearbeiten“ in `my-listings-page.html` ergänzen; Tests aus 1.1 und 1.2 sind grün

## 3. Abschluss

- [x] 3.1 `npm test -- --watch=false` und `npm run build` im Frontend sind grün
- [x] 3.2 Bestehende Frontend-Tests bleiben grün; Backend unverändert
