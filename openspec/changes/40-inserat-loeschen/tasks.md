# Tasks

## 1. Tests

- [x] 1.1 Integrationstests für Löschen mit Trait `Req=REQ-INS-03` schreiben: Besitzer → 204 und kein Datensatz mehr, fremdes Inserat → 403 und unverändert, ohne Login → 401, unbekannt → 404
- [x] 1.2 Integrationstests für das Markieren als verkauft schreiben: Besitzer → 200 mit `isSold: true` und gespeichert, fremdes Inserat → 403 und unverkauft, ohne Login → 401, unbekannt → 404, erneut → 200
- [x] 1.3 Test ergänzen, dass ein gelöschtes Inserat über keine Abfrage auf die Inserate mehr auffindbar ist (und damit nicht in der Suche erscheinen kann)

## 2. Implementierung

- [x] 2.1 `Listing.IsSold` und die Konfiguration im `KupidoDbContext` ergänzen; Migration `AddListingSold` anlegen
- [x] 2.2 `ListingDto` um `isSold` erweitern
- [x] 2.3 `IListingRepository.Remove` und `ListingDeleteResult` ergänzen
- [x] 2.4 `IListingService.DeleteAsync`/`MarkAsSoldAsync` im `ListingService` umsetzen
- [x] 2.5 `ListingsController` um `DELETE /api/listings/{id}` und `POST /api/listings/{id}/sold` ergänzen; Tests aus 1.1–1.3 sind grün

## 3. Abschluss

- [x] 3.1 `dotnet build backend` und `dotnet test backend` sind grün
