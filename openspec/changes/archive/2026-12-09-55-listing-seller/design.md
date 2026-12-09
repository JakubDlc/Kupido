# Design

## Kontext

Siehe proposal.md. Ist-Stand auf `main`:

- `Listing` hat keinen Besitzer; `ListingsController` hat kein `[Authorize]`, `POST /api/listings` ist also anonym erreichbar.
- Auth (#12) liefert per JWT die Benutzer-ID; `ClaimsPrincipalExtensions.TryGetUserId` liest sie, `FavoritesController` nutzt das Muster bereits.
- `ListingsCreateTests` laufen über `ListingsApiFactory` gegen EF InMemory ohne Testauthentifizierung. Alle anderen Integrationstests nutzen `KupidoApiFactory` (PostgreSQL per Testcontainers, `TestAuthHandler`, Test-User in der `Users`-Tabelle).

## Ziele / Nicht-Ziele

**Ziele:** Fremdschlüssel in der Datenbank erzwingen; Verkäufer ausschließlich serverseitig bestimmen.

**Nicht-Ziele:** Navigationseigenschaften oder Verkäuferdaten im DTO; Umgang mit gelöschten Benutzern.

## Entscheidungen

### Endpunkt

| Methode | Route | Erfolg | Fehler |
|---|---|---|---|
| `POST` | `/api/listings` | 201 mit `ListingDto` (neu: `sellerId`) | 400 wie bisher; **neu** 401 ohne Anmeldung |

`[Authorize]` an `CreateListing`. Der Controller liest die User-ID mit `User.TryGetUserId` (sonst 401, wie in `FavoritesController`) und gibt sie an `IListingService.CreateAsync(sellerId, request, …)` weiter. Die Autorisierung läuft vor der Modellvalidierung, ein anonymer Aufruf mit ungültigem Body bekommt also 401, nicht 400.

### Fremde `sellerId` im Request

`CreateListingRequest` bekommt **kein** `SellerId`-Feld. System.Text.Json ignoriert unbekannte Eigenschaften, eine mitgeschickte `sellerId` hat damit keine Wirkung. Alternative „Feld annehmen und mit 400 ablehnen“ verworfen: die Anforderung verlangt Ignorieren, und ein zusätzliches Feld lädt zu Fehlern ein.

### Datenmodell und Migration

- `Listing.SellerId` (Guid, Pflicht) und Navigation `Listing.Seller` (`User`).
- Fremdschlüssel `Listings.SellerId → Users.Id` mit `OnDelete(Restrict)`: Inserate verschwinden nicht unbemerkt; Kontolöschung ist nicht im Scope. Alternative `Cascade` (wie bei Favoriten) verworfen, weil das beim späteren Löschen eines Kontos still Inserate und damit Nachrichtenverläufe entfernen würde. Das sollte bewusst entschieden werden.
- Index auf `SellerId` (EF legt ihn für den Fremdschlüssel an), nützlich für REQ-INS-02 und „meine Inserate“.
- Migration `AddListingSeller` in `backend/Kupido.Api/Data/Migrations`: `AddColumn SellerId uuid NOT NULL`, Index, Fremdschlüssel. EF setzt für bestehende Zeilen den Standardwert `00000000-…`, der keinen Benutzer trifft. Bei vorhandenen Inseraten **schlägt die Migration deshalb beim Anlegen des Fremdschlüssels fehl** (gewollt, siehe Migrationsplan).

### Tests

- `ListingsCreateTests` wird von `IntegrationTest` abgeleitet und nutzt `KupidoApiFactory`: echte PostgreSQL-Datenbank (Fremdschlüssel wird geprüft), Test-User über `CreateTestUserAsync` als Verkäufer. `ListingsApiFactory` wird gelöscht; Prüfung „nichts gespeichert“ liest weiter direkt aus der Datenbank.
- Neue Tests (Trait `Req=REQ-INS-01`): Verkäufer = eingeloggter Benutzer; fremde `sellerId` im Body wird ignoriert; anonym → 401 und nichts gespeichert.
- `FavoritesApiTests.CreateListingAsync` legt einen Test-User als Verkäufer an.

## Risiken / Trade-offs

- [Migration scheitert bei vorhandenen Inseraten] → Nur Entwicklungs- und Demodaten betroffen; Abhilfe im Migrationsplan, Hinweis im PR.
- [Gültiges Token eines nicht (mehr) existierenden Benutzers] → Fremdschlüsselverletzung, 500. Heute nur theoretisch (keine Kontolöschung); bei Kontolöschung neu bewerten.
- [BREAKING 401] → Es gibt noch keinen Aufrufer im Frontend. Die Demo-Datenvorlage aus #8 (`demo/kupido-demo.json`) ist eine statische Vorlage, ruft die API nicht auf und ordnet Inserate schon über `sellerKey` einem Konto zu.

## Migrationsplan

1. Deploy: Die API wendet `AddListingSeller` beim Start an.
2. Hat die lokale Datenbank schon Inserate, bricht der Start ab. Dann Inserate löschen (`DELETE FROM "Favorites"; DELETE FROM "Listings";`) oder das Volume neu anlegen (`docker compose down -v`).
3. Rollback: `dotnet ef database update AddFavorites` (vorherige Migration) entfernt Fremdschlüssel, Index und Spalte.
