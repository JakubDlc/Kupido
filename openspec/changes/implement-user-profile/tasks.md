# Tasks

## 1. Voraussetzungen und Backend-Vertrag

- [ ] 1.1 GitHub-Issue-Nummer für AP 3.2 ergänzen und Branch `feature/<issue-number>-implement-user-profile` verwenden.
- [ ] 1.2 AP 3.1-Schnittstellen (`TryGetUserId`, `[Authorize]`, JWT-Claims, `GET /api/auth/me`) gegen den aktuellen Zielbranch prüfen und unverändert wiederverwenden.
- [ ] 1.3 AP 4.1 abschließen oder den Vertrag für `Listing.SellerId`/`UserId`, Listing-Response und Paging verbindlich freigeben.
- [ ] 1.4 Offene Entscheidungen zu Profilvalidierung, Fehlerantworten, verkauften Inseraten, API-Routen und REQ-ID-Konvention vor Implementierungsbeginn entscheiden.

## 2. Backend

- [ ] 2.1 Tests für `REQ-USR-01` schreiben: eigenes Profil abrufen, Änderungen persistieren und nach erneutem Abruf sehen; xUnit-Traits setzen; Tests schlagen zunächst fehl.
- [ ] 2.2 xUnit-Test für `REQ-USR-01` schreiben: Profiländerung mit fremder User-ID/Route wird abgewiesen und verändert B nicht.
- [ ] 2.3 xUnit-Test für `REQ-USR-01` schreiben: anonymer, ungültiger und abgelaufener JWT erhalten 401.
- [ ] 2.4 `UserProfileDto`, `UpdateUserProfileRequest`, Profil-Service/-Repository und `UsersController` mit `GET/PUT /api/users/me` umsetzen; Controller-Logik bleibt schichtkonform.
- [ ] 2.5 Listing-Besitzerbezug aus AP 4.1 übernehmen/ergänzen und EF-Core-Migration inklusive Umgang mit bestehenden Listings planen und ausführen.
- [ ] 2.6 Test für `REQ-USR-02` schreiben: bei eigenen und fremden Inseraten liefert `GET /api/listings/mine` ausschließlich eigene, serverseitig gefilterte Einträge.
- [ ] 2.7 `IListingRepository`, `ListingRepository`, `IListingService`, `ListingService` und Controller um `GET /api/listings/mine?page&pageSize` erweitern; Paging und `ProblemDetails` validieren.

## 3. Angular

- [ ] 3.1 Tests `it('REQ-USR-01: ...')` für den Profil-Service und das Profilformular schreiben: Laden, Name/Ort/Telefon speichern, erneutes Anzeigen und verständliche API-Fehler; Tests schlagen zunächst fehl.
- [ ] 3.2 `ProfileService` und `ProfilePage` als Standalone Feature umsetzen; bestehende Auth-Interceptor-/Guard-Konvention und Reactive Forms verwenden.
- [ ] 3.3 Tests `it('REQ-USR-02: ...')` für die Inseratliste schreiben: eigene API-Daten rendern, fremde Daten werden nicht dargestellt, leerer Erfolg zeigt den Leerzustand, API-Fehler zeigen eine Meldung.
- [ ] 3.4 `MyListingsPage` als Standalone Feature umsetzen und die Platzhalter-Routen `/profile` und `/my-listings` ersetzen; Navigation/Verlinkung mit dem vorhandenen Header prüfen.

## 4. Integration und Abschluss

- [ ] 4.1 API-Verträge, Migration und offene Annahmen im PR mit der Issue-Nummer und den REQ-IDs dokumentieren; keine Profil- oder Auth-Secrets eintragen.
- [ ] 4.2 `dotnet build backend`, passende `dotnet test`-Filter für `REQ-USR-01`/`REQ-USR-02`, `npm test -- --watch=false` und ein Compose-Start mit angewendeter Migration ausführen; alle Tests müssen grün sein.

