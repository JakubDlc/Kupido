# Tasks

## 1. Voraussetzungen und Backend-Vertrag
- [x] 1.1 GitHub-Issue #48 und Branch `feature/48-implement-user-profile` verwenden.
- [x] 1.2 AP-3.1-Claims, `[Authorize]` und `TryGetUserId` geprueft und wiederverwendet.
- [x] 1.3 AP 4.1 aus `main` integriert; `SellerId`, `ListingDto`, `IsSold`, `PagedResult<T>` wiederverwendet.
- [x] 1.4 Verbindliche Entscheidungen dokumentiert.

## 2. Backend
- [x] 2.1 Tests fuer `REQ-USR-01` schreiben: eigenes Profil abrufen und speichern.
- [x] 2.2 Isolationstest fuer Profil/User-ID und fremde Profile.
- [x] 2.3 Tests fuer anonyme/ungueltige Identitaet und fehlenden DB-User.
- [x] 2.4 Profil-DTOs, Repository/Service und `UsersController` umsetzen.
- [x] 2.5 EF-Core-Migration fuer Profilfelder erstellen.
- [x] 2.6 Test fuer `REQ-USR-02`: nur eigene Listings, inklusive verkaufter Listings.
- [x] 2.7 `/api/listings/mine` mit serverseitigem Filter und Paging umsetzen.

## 3. Angular
- [x] 3.1 Profil-Service/Formular-Tests fuer `REQ-USR-01` schreiben.
- [x] 3.2 Profilseite mit Reactive Forms umsetzen.
- [x] 3.3 Inseratliste/Empty-State-Tests fuer `REQ-USR-02` schreiben.
- [x] 3.4 Geschuetzte Profil- und Meine-Inserate-Routen umsetzen.

## 4. Integration und Abschluss
- [x] 4.1 API-Vertraege und REQ-IDs in Change, Tests und PR-Vorbereitung dokumentieren.
- [ ] 4.2 Build, Tests und Compose-Start mit Migration ausfuehren.
