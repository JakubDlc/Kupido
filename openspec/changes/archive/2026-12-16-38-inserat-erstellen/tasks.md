# Tasks

## 1. Tests

- [x] 1.1 Tests für REQ-INS-01 mit Trait `Req=REQ-INS-01` schreiben: gültiges Inserat → 201 und gespeichert, jedes fehlende Pflichtfeld → 400 ohne Speichern, leerer Titel → 400, ungültiger Preis → 400; Tests schlagen zunächst fehl
- [x] 1.2 Tests für die Bildgrenze schreiben: fünf Bilder → 201, sechs Bilder → 400 ohne Speichern; Tests schlagen zunächst fehl

## 2. Implementierung

- [x] 2.1 Entität `Listing`, `KupidoDbContext` mit EF-Core-Konfiguration und Migration `CreateListings` anlegen
- [x] 2.2 DTOs `CreateListingRequest` und `ListingDto` mit Validierungsregeln erstellen
- [x] 2.3 `IListingRepository`/`ListingRepository` und `IListingService`/`ListingService` umsetzen
- [x] 2.4 `ListingsController` mit `POST /api/listings` und 201-Antwort umsetzen; Tests aus 1.1 und 1.2 sind grün
- [x] 2.5 `Program.cs` um DbContext, Repository, Service und Migrationen beim Start ergänzen

## 3. Abschluss

- [x] 3.1 `dotnet build backend` und `dotnet test backend` sind grün; Migration und API-Start geprüft
