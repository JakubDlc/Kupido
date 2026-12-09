# Tasks

## 1. Tests

- [x] 1.1 Backend-Integrationstests mit Trait `Req=REQ-INS-04`: anonymes `GET /api/listings/{id}` → 200 mit allen Daten und `sellerName`
- [x] 1.2 Backend-Test: mehrere Bild-URLs erscheinen vollständig in der Antwort
- [x] 1.3 Backend-Test: unbekanntes Inserat → 404 als ProblemDetails
- [x] 1.4 Angular-Test der Detailseite: Bilder, Daten und Verkäufername werden gerendert; Fehlerzustand zeigt eine Meldung

## 2. Implementierung

- [x] 2.1 `ListingDetailDto` mit `sellerName` ergänzen
- [x] 2.2 `IListingRepository.GetByIdWithSellerAsync` und `IListingService.GetByIdAsync` umsetzen
- [x] 2.3 `GET /api/listings/{id}` im `ListingsController` öffentlich bereitstellen; Tests aus 1.1–1.3 sind grün
- [x] 2.4 Angular: `ListingService`, Modell und `ListingDetailPage` mit Template anlegen
- [x] 2.5 Route `listings/:id` ohne `authGuard` auf die Detailseite umstellen; Test aus 1.4 ist grün

## 3. Abschluss

- [x] 3.1 `dotnet build backend` und `dotnet test backend` sind grün
- [x] 3.2 `npm test -- --watch=false` und `npm run build` im Frontend sind grün
