# Tasks

## 1. Datenmodell und Migration

- [ ] 1.1 `Listing.SellerId` (Guid) und Navigation `Seller` ergänzen; in `KupidoDbContext` Pflicht-Fremdschlüssel auf `Users` mit `OnDelete(Restrict)` konfigurieren. Prüfen: `dotnet build backend` ist grün.
- [ ] 1.2 Migration `AddListingSeller` in `backend/Kupido.Api/Data/Migrations` erzeugen (`dotnet ef migrations add AddListingSeller`). Prüfen: Migration enthält Spalte `SellerId uuid NOT NULL`, Index und Fremdschlüssel; `TestDatabaseTests.AllRegisteredDbContexts_HaveAllMigrationsApplied` ist grün.
- [ ] 1.3 `FavoritesApiTests.CreateListingAsync` legt einen Test-User als Verkäufer an. Prüfen: `dotnet test backend --filter "Req=REQ-FAV-01"` → 22 bestanden.

## 2. Verkäufer beim Anlegen (REQ-INS-01)

- [ ] 2.1 `ListingsCreateTests` auf `IntegrationTest`/`KupidoApiFactory` umstellen, Requests als Test-User senden, `ListingsApiFactory` löschen. Prüfen: die 11 bestehenden REQ-INS-01-Tests sind nach der Umstellung grün (vor 2.3 rot, weil `SellerId` fehlt).
- [ ] 2.2 Neue Tests mit Trait `Req=REQ-INS-01`: `CreateListing_AsLoggedInUser_SetsSellerToThatUser`, `CreateListing_WithForeignSellerIdInBody_IgnoresItAndUsesLoggedInUser`, `CreateListing_WithoutLogin_Returns401AndPersistsNothing`. Prüfen: Tests laufen zuerst rot.
- [ ] 2.3 `ListingDto` um `SellerId` erweitern; `IListingService.CreateAsync(sellerId, request, …)`; `ListingsController.CreateListing` mit `[Authorize]`, User-ID per `TryGetUserId` (sonst 401). Prüfen: `dotnet test backend --filter "Req=REQ-INS-01"` → 14 bestanden.

## 3. Abschluss

- [ ] 3.1 `dotnet build backend` und `dotnet test backend` vollständig grün; `docker compose up -d --build` startet, die API wendet die Migration auf eine leere Datenbank an und `scripts/smoke-compose.sh` ist grün.

## Workflow follow-up

- Change im selben PR archivieren (Spec nach `openspec/specs/listings/spec.md`).
- PR nach `main` mit „Closes #55“, Review durch Wojciech; Hinweis auf das Fehlschlagen der Migration bei vorhandenen Inseraten.
