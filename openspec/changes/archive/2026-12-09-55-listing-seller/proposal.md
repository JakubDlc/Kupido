# Proposal

## Warum

Issue #55 (REQ-INS-01, AP 4.1). Inserate aus #38 haben keinen Besitzer, weil die Authentifizierung (#12) damals noch nicht auf `main` war. Ohne Verkäufer am Inserat lassen sich weder Nachrichten an den Verkäufer (#21, #23) noch „nur das eigene Inserat bearbeiten“ (REQ-INS-02, #39) umsetzen. #12 ist inzwischen gemerged (PR #44), der eingeloggte Benutzer ist also bekannt.

## Änderungen

- Ein Inserat bekommt einen Verkäufer: Pflichtfeld `SellerId` (Guid) mit Fremdschlüssel auf `Users`.
- `POST /api/listings` setzt den Verkäufer auf den eingeloggten Benutzer. Eine vom Client mitgeschickte `sellerId` wird ignoriert.
- Die Antwort (`ListingDto`) enthält `sellerId`.
- **BREAKING:** `POST /api/listings` verlangt eine Anmeldung. Ohne Login antwortet die API mit 401 und speichert nichts. Bisher war der Endpunkt ohne Login erreichbar, weil am Controller kein `[Authorize]` stand.
- **BREAKING (Datenbank):** Migration `AddListingSeller` fügt eine NOT-NULL-Spalte mit Fremdschlüssel hinzu. Sie setzt eine leere Tabelle `Listings` voraus und schlägt bei vorhandenen Inseraten fehl.

Betroffene REQ-IDs: REQ-INS-01 (erweitert um zwei Requirements).

## Capabilities

### New Capabilities

### Modified Capabilities

- `listings`: Verkäufer am Inserat und Anmeldepflicht beim Anlegen. Die Capability wird vom noch nicht archivierten Change `38-inserat-erstellen` eingeführt und liegt deshalb noch nicht in `openspec/specs/`; das Delta enthält nur ADDED-Requirements, die bestehenden Requirements aus #38 bleiben unverändert.

## Auswirkungen

- `backend/Kupido.Api/`: Entität `Listing`, `KupidoDbContext`, `ListingDto`, `ListingsController`, `IListingService`/`ListingService`, neue Migration `AddListingSeller`.
- `backend/Kupido.Tests/`: `ListingsCreateTests` (REQ-INS-01) laufen künftig gegen die Testdatenbank mit Test-User als Verkäufer; `ListingsApiFactory` (InMemory) entfällt. Der Hilfscode `CreateListingAsync` in `Favorites/FavoritesApiTests.cs` (REQ-FAV-01) muss einen Verkäufer setzen, weil der Fremdschlüssel sonst greift; die Favoriten-Tests selbst ändern sich nicht.
- `docker-compose.yml` unverändert. Bestehende lokale Datenbanken mit Inseraten müssen geleert werden (siehe design.md).

## Außerhalb des Scopes

- Bearbeiten, Löschen oder „verkauft“ markieren (REQ-INS-02/03).
- Verkäuferdaten (Name, E-Mail) in der Antwort oder eine Detailseite (REQ-INS-04).
- Liste „meine Inserate“, Nachrichten (#21, #23).
- Frontend: Es gibt noch kein Formular zum Anlegen eines Inserats.
- Löschen von Benutzerkonten und was dann mit ihren Inseraten passiert.
