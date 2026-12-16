# Tasks

## 1. Tests

- [x] 1.1 Integrationstest mit Trait `Req=REQ-INS-03` schreiben: Besitzer löscht ein Inserat mit Konversation → 409 als ProblemDetails, Grund genannt, Inserat/Konversation/Nachricht bleiben gespeichert
- [x] 1.2 Nachweisen, dass der Test vor der Korrektur mit 500 fehlschlägt
- [x] 1.3 Bestehende Löschtests (204 ohne Konversation, 403, 401, 404) bleiben grün

## 2. Implementierung

- [x] 2.1 `IListingRepository.HasConversationsAsync`/`ListingRepository.HasConversationsAsync` ergänzen
- [x] 2.2 `ListingDeleteStatus.HasConversations` ergänzen und in `ListingService.DeleteAsync` vor dem Löschen prüfen
- [x] 2.3 `ListingsController.DeleteListing` um die 409-Antwort als ProblemDetails ergänzen; Tests aus 1.1–1.3 sind grün

## 3. Abschluss

- [x] 3.1 `AllowMissingPrunePackageData=true dotnet build backend` und `AllowMissingPrunePackageData=true dotnet test backend` sind grün
