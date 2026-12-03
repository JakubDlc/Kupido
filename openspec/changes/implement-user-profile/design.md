# Design

## Kontext

Die Authentifizierung aus AP 3.1 liefert die Benutzeridentität im JWT und stellt `GET /api/auth/me`, den Angular-`authGuard` und den Bearer-Interceptor bereit. Die aktuelle `User`-Entity enthält jedoch nur ID, E-Mail, Passwort-Hash und Erstellungsdatum. Die aktuelle `Listing`-Entity enthält keinen Besitzer und die Listing-API nur den Create-Endpunkt. Das Design ist deshalb von der Fertigstellung bzw. Freigabe der AP-4.1-Schnittstelle abhängig.

## API-Entscheidungen

| Methode | Route | Erfolg | Fehler |
|---|---|---|---|
| `GET` | `/api/users/me` | `200 UserProfileDto` | `401` ohne/mit ungültigem JWT, `404 ProblemDetails` bei nicht auflösbarer Identität |
| `PUT` | `/api/users/me` | `200 UserProfileDto` mit gespeicherten Werten | `400 ProblemDetails` bei Validierungsfehlern, `401` ohne/mit ungültigem JWT, `404` bei nicht auflösbarer Identität |
| `GET` | `/api/listings/mine?page=1&pageSize=20` | `200 PagedResult<ListingDto>` | `400 ProblemDetails` bei ungültigem Paging, `401` ohne/mit ungültigem JWT |

Die `/me`-Route stützt sich auf die vorhandene `TryGetUserId`-Konvention und verhindert, dass ein Client eine fremde User-ID übermittelt. `[Authorize]` und die bestehende JWT-Middleware stützen `401`; `ProblemDetails` und Paging entsprechen `AGENTS.md`. Die Antwort verwendet ausschließlich DTOs.

Vorgesehene DTOs:

- `UserProfileDto { Id, Email, Name, Location, Phone }` — E-Mail ist lesbar, aber in diesem Change nicht bearbeitbar.
- `UpdateUserProfileRequest { Name, Location, Phone }`.
- `ListingDto` und `PagedResult<T>` werden für „Meine Inserate“ wiederverwendet, sofern AP 4.1 keine inkompatible Variante festlegt.

## Persistenz und Schichten

- `User` erhält die Profilfelder `Name`, `Location` und `Phone`; Feldlängen und Optionalität bleiben bis zur Teamentscheidung offen.
- `Listing` benötigt einen Besitzerbezug (`SellerId`/`UserId`) mit Foreign Key auf `User`. Die genaue Benennung muss AP 4.1 übernehmen, damit keine parallelen Modelle entstehen.
- Controller delegieren an `IUserProfileService` beziehungsweise `IListingService`; EF Core wird nur in Repositories verwendet.
- `GetMineAsync` filtert serverseitig mit dem aus dem JWT gelesenen User-Id-Wert und führt erst danach Paging und Projektion aus. Fremde Inserate dürfen weder über Query-Parameter noch durch Client-seitiges Filtern in die Antwort gelangen.
- Eine EF-Core-Migration ergänzt die User-Spalten und, falls erforderlich, den Listing-Fremdschlüssel. Bestehende Listings müssen vor Einführung eines nicht-nullbaren Besitzers migriert/zugeordnet werden; das ist vor `apply` zu klären.

## Angular-Plan

```text
frontend/src/app/features/profile/
  profile.service.ts
  profile-page.ts
  profile-page.html
  profile-page.spec.ts
  my-listings-page.ts
  my-listings-page.html
  my-listings-page.spec.ts
```

`ProfileService` kapselt beide API-Aufrufe. `ProfilePage` lädt beim Öffnen das eigene Profil, bindet ein Reactive Form und zeigt Erfolg/Fehler verständlich an. `MyListingsPage` lädt die paginierte Liste, rendert vorhandene eigene Einträge und zeigt bei einer leeren Liste einen verständlichen Hinweis. Beide Routen bleiben durch den vorhandenen `authGuard` geschützt; der vorhandene Interceptor setzt den JWT.

Die Darstellung verwendet bestehende Listing-DTO-Felder und vorhandene UI-Konventionen. Eine neue globale State-Bibliothek ist nicht vorgesehen.

## Tests

- xUnit-Integrationstests über die bestehende Test-Factory mit zwei Testbenutzern, realer Users-/Listings-Persistenz, JWT-/Test-Auth und `Trait("Req", "REQ-USR-...")`.
- Angular-Tests mit HTTP-Mocks, REQ-ID im Testtitel, Formularvalidierung, Speichern/Neuladen, API-Fehler und Leerzustand.
- Der Test für fremde Inserate muss mindestens einen eigenen und einen fremden Listing-Datensatz anlegen und die Antwort ausschließlich auf den JWT-Benutzer zurückführen.

## Compose und Betrieb

Keine neuen Services, Ports oder Umgebungsvariablen. `docker compose up` muss die neue EF-Core-Migration beim bestehenden API-Start anwenden können.

