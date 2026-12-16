# Design

## Kontext

AP 4.1 ist im Zielstand vorhanden: `Listing.SellerId`/`Seller`, `IsSold`, `ListingDto` und `PagedResult<T>` sind verbindlich. Diese Change ergaenzt nur Profilfelder, Profilrouten und die owner-gefilterte Abfrage.

## API-Entscheidungen

| Methode | Route | Erfolg | Fehler |
|---|---|---|---|
| `GET` | `/api/users/me` | `200 UserProfileDto` | `401` ohne/mit ungueltigem JWT, `404` bei gueltigem Token ohne DB-Datensatz |
| `PUT` | `/api/users/me` | `200 UserProfileDto` | `400 ValidationProblemDetails`, `401` ohne/mit ungueltigem JWT, `404` bei fehlendem DB-Datensatz |
| `GET` | `/api/listings/mine?page=1&pageSize=20` | `200 PagedResult<ListingDto>` inklusive `IsSold` | `400` bei ungueltigem Paging, `401` ohne/mit ungueltigem JWT |

Die Identity wird ausschliesslich mit `TryGetUserId` aus validierten Claims gelesen. Es gibt keine User-ID in Query, Route oder Body. Antworten enthalten nur DTOs. `/mine` filtert serverseitig nach `SellerId` und liefert auch verkaufte/deaktivierte eigene Inserate.

DTOs: `UserProfileDto { Id, Email, Name, Location, Phone }` und `UpdateUserProfileRequest { Name, Location, Phone }`. E-Mail ist lesbar, aber nicht bearbeitbar.

## Persistenz und Schichten

- `User` erhaelt `Name` (Pflicht, getrimmt, 2-100), `Location` (optional, max. 100) und `Phone` (optional, max. 30, nur `[0-9+ /-]`).
- Der vorhandene AP-4.1-Besitzerbezug `Listing.SellerId` mit Foreign Key auf `User` wird unveraendert verwendet.
- Controller delegieren an Services; EF Core bleibt in Repositories.
- Eine EF-Core-Migration ergaenzt nur die User-Spalten.

## Angular-Plan

`frontend/src/app/features/profile/` enthaelt Service, Profilseite und Meine-Inserate-Seite. Beide Routen bleiben durch `authGuard` geschuetzt. Die Inseratliste rendert Status (`Aktiv`, `Verkauft` bzw. `Deaktiviert`) und einen Empty State mit CTA zum Erstellen.

## Tests

xUnit-Integrationstests decken Profil laden/speichern, Validierung, JWT-Isolation, fehlenden User sowie owner-gefilterte Listings ab. Angular-Tests decken Service, Formular, Fehler, Liste und Empty State ab. Jeder Test verwendet `Trait("Req", "REQ-USR-01")` oder `Trait("Req", "REQ-USR-02")`.

## Verbindliche Entscheidungen

REQ-IDs sind `REQ-USR-01` und `REQ-USR-02`; Routen sind `/api/users/me`, `/api/listings/mine`; ein gueltiges Token ohne User ergibt `404`; alle eigenen Listings inklusive `IsSold` werden angezeigt.
