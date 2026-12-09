# Tasks

## 1. Tests

- [x] 1.1 Tests für REQ-INS-02 mit Trait `Req=REQ-INS-02` schreiben: Besitzer bearbeitet sein Inserat → 200 und gespeichert, Besitzer wird beim Anlegen gespeichert, fremdes Inserat → 403 ohne Änderung, ohne Login → 401, unbekanntes Inserat → 404, ungültige Angaben → 400 ohne Änderung; Tests schlagen zunächst fehl

## 2. Implementierung

- [x] 2.1 Besitzer über `Listing.SellerId` aus #55 (ursprünglich eigene Spalte und Migration, beim Abgleich mit `main` durch die Version aus #55 ersetzt)
- [x] 2.2 `UpdateListingRequest` mit denselben Validierungsregeln wie beim Anlegen erstellen
- [x] 2.3 `UpdateAsync` in Service und Repository umsetzen (404/403/Erfolg, Felder aktualisieren)
- [x] 2.4 `ListingsController` um `PUT /api/listings/{id}` ergänzen; Tests aus 1.1 sind grün

## 3. Abschluss

- [x] 3.1 `dotnet build backend` und `dotnet test backend` sind grün
