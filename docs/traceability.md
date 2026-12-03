# Traceability-Matrix

Anforderung → Issue → Spec-Szenario → Test → PR für Kupido (AP 8.2, Issue #28).
Die Matrix wird bis Projektende gepflegt. Stand: 3. Dezember 2026, `main` nach PR #49.

## So ergänzt du deine Zeile nach einem Merge

1. Nach dem Merge deines PRs einen Branch `docs/28-<kurzname>` von `main` anlegen.
2. In der **Übersicht** die Zeile deiner REQ-ID ergänzen: Issue, Spec, Tests, PR, Status. Gibt es die REQ-ID noch nicht, eine neue Zeile im passenden Modul einfügen.
3. Einen **Detailabschnitt** wie bei REQ-NF-03 anlegen: pro Spec-Szenario die Testmethode(n) eintragen. Die Testnamen findest du mit
   ```bash
   grep -rn 'Trait("Req", "REQ-XXX-NN")' -A1 backend/Kupido.Tests
   grep -rn "REQ-XXX-NN" frontend/src --include=*.spec.ts
   ```
   und die Anzahl mit `dotnet test backend --filter "Req=REQ-XXX-NN"`.
4. Commit `docs(traceability): REQ-XXX-NN ergänzen (#28)`, PR nach `main` mit „Teil von #28“.

**Status-Werte:** `offen` (nur Issue) · `Spec` (Spec gemerged, nicht umgesetzt) · `in Arbeit` (Umsetzungs-PR offen) · `umgesetzt` (Code und Tests auf `main`) · `archiviert` (umgesetzt und Change archiviert, Spec liegt in `openspec/specs/`).

Abkürzung: `changes/…` steht für `openspec/changes/…`.

## Übersicht

| Anforderung | Beschreibung | Issue | Spec + Szenario | Tests | PR | Status |
|---|---|---|---|---|---|---|
| **Auth & Profil** | | | | | | |
| – (keine REQ-ID) | Registrierung, Login, Logout (JWT) | #12 | – | – | #44 (offen) | in Arbeit. Das Issue hat noch keine REQ-ID. |
| **Inserate** | | | | | | |
| REQ-INS-01 | Inserat erstellen (Pflichtfelder, bis zu 5 Bilder) | #38 | `changes/38-inserat-erstellen/specs/listings/spec.md`: 2 Requirements, 6 Szenarien ([Details](#req-ins-01)) | 11 (`ListingsCreateTests`) | #45 | umgesetzt (Change noch nicht archiviert) |
| REQ-INS-02 | Inserat bearbeiten | #39 | – | – | – | offen |
| REQ-INS-03 | Inserat löschen oder als verkauft markieren | #40 | – | – | – | offen |
| REQ-INS-04 | Detailseite eines Inserats | #41 | – | – | – | offen |
| **Suche** | | | | | | |
| REQ-SRCH-01 | Suche per Begriff in Titel und Beschreibung | #26 | – | – | – | offen |
| REQ-SRCH-02 | Filter nach Kategorie | #29 | – | – | – | offen |
| REQ-SRCH-03 | Filter nach Preisspanne | #30 | – | – | – | offen |
| REQ-SRCH-04 | Filter nach Ort | #31 | – | – | – | offen |
| REQ-SRCH-05 | Filter nach Zustand | #32 | – | – | – | offen |
| REQ-SRCH-06 | Sortierung (neueste, Preis auf-/absteigend) | #33 | – | – | – | offen |
| REQ-SRCH-07 | Paging der Ergebnisse | #34 | – | – | – | offen |
| REQ-SRCH-08 | Filter frei kombinierbar | #35 | – | – | – | offen |
| REQ-SRCH-09 | Startseite mit Liste, Filterleiste, Suchfeld, Sortierung, Pagination | #36 | – | – | – | offen |
| REQ-SRCH-10 | Meldung bei leerem Ergebnis | #37 | – | – | – | offen |
| **Nachrichten** | | | | | | |
| REQ-MSG-01 | Verkäufer kontaktieren, antworten, nicht sich selbst schreiben | #21 (API), #25 (UI) | `changes/21-send-message/specs/messaging/spec.md` (4 Requirements); UI: `changes/25-messaging-ui/specs/messaging/spec.md` | – | Spec: #22, #27 | Spec |
| REQ-MSG-02 | Posteingang, ungelesen markieren, Konversation öffnen (403 für Fremde) | #23 (API), #25 (UI) | `changes/23-inbox/specs/messaging/spec.md` (3 Requirements); UI: `changes/25-messaging-ui/specs/messaging/spec.md` | – | Spec: #24, #27 | Spec |
| **Favoriten** | | | | | | |
| REQ-FAV-01 | Inserat merken, entfernen, eigene Merkliste; Merken-Button und Seite „Merkliste“ | #17 (API), #19 (UI) | API: `openspec/specs/favorites/spec.md`: 4 Requirements, 9 Szenarien ([Details](#req-fav-01)); UI: `changes/19-favorites-ui/specs/favorites/spec.md` | 22 (`Favorites/FavoritesApiTests`, `Favorites/FavoriteServiceTests`) | API: Spec #18, Code #49; UI-Spec: #20 | teilweise: API (#17) archiviert, UI (#19) Spec |
| **Oberfläche** | | | | | | |
| REQ-UI-01 | Responsiver App-Rahmen; Design-System und gemeinsame Komponenten | #3, #4 | `changes/3-frontend-shell/specs/responsive-shell/spec.md` | `frontend/src/app/layout/header/header.spec.ts` | #10 | teilweise: #3 umgesetzt (Change nicht archiviert), #4 offen |
| REQ-UI-02 | Verständliche Fehlermeldungen der API | #5 | – | – | – | offen |
| **Nichtfunktional** | | | | | | |
| REQ-NF-01 | Frontend greift nur über die REST-API zu | #5 | – | – | – | offen |
| REQ-NF-03 | Automatisierte Tests: Testinfrastruktur (AP 8.1a), Coverage in CI (AP 8.1b) | #13, #15, #7 | `openspec/specs/test-infrastructure/spec.md`: 3 Requirements, 6 Szenarien ([Details](#req-nf-03)); CI: `changes/15-ci-coverage/specs/test-infrastructure/spec.md` | 13 (`Infrastructure/*Tests`) | Spec: #14, Code: #43, #49; CI-Spec: #16 | teilweise: AP 8.1a archiviert, AP 8.1b Spec, #7 offen |
| REQ-NF-04 | Start mit Docker Compose; Demo-Datenvorlage | #6, #8 | `changes/6-compose/specs/devops/spec.md`, `changes/8-demo-data/specs/demo-fixtures/spec.md` | `HealthTests` (2), `demo/kupido-demo.test.mjs` (2), `scripts/smoke-compose.sh` | #11, #42, #9 | umgesetzt (Changes nicht archiviert) |
| REQ-NF-05 | CI und Repository-Regeln | #7 | – | – | – | offen |
| **Doku** | | | | | | |
| – (keine REQ-ID) | Traceability-Matrix (AP 8.2) | #28 | – | – | dieser PR | in Arbeit |

## Details

### REQ-NF-03

Spec: `openspec/specs/test-infrastructure/spec.md` (archiviert aus `changes/archive/2026-12-02-13-test-infrastructure/`) · Issue #13 · PR #43 (Code), #14 (Spec); PR #49 hat die Test-User um echte Einträge in der Users-Tabelle und den Abgleich mit den JWT-Claims ergänzt.
Tests: `backend/Kupido.Tests/Infrastructure/`. `dotnet test backend --filter "Req=REQ-NF-03"` → **13 bestanden**.

| Requirement | Szenario | Test(s) |
|---|---|---|
| Integrationstests gegen eine isolierte Testdatenbank | Testlauf nutzt eigene Datenbank | `TestDatabaseTests.App_UsesContainerDatabase_NotComposeDatabase`, `TestDatabaseTests.AllRegisteredDbContexts_HaveAllMigrationsApplied` |
| | Tests sind voneinander unabhängig | `TestDatabaseTests.Isolation_FirstTest_StartsWithEmptyDatabase`, `TestDatabaseTests.Isolation_SecondTest_StartsWithEmptyDatabase`, `TestDatabaseTests.ResetDatabase_RemovesData_KeepsMigrationHistory` |
| Test-User-Helper | Angemeldeter Test-Benutzer | `TestUserHelperTests.ClientAsUser_ProtectedEndpoint_IsAuthenticatedAsThatUser`, `TestUserHelperTests.ClientAsUser_RealAuthMeEndpoint_ReturnsSeededUser`, `TestUserHelperTests.CreateTestUser_ExistsInUsersTable`, `TestUserHelperTests.TestUserClaims_MatchClaimsOfRealJwt`, `TestUserHelperTests.CreateTestUser_WithRegisteredSeeder_UsesSeededUser` |
| | Anonymer Client | `TestUserHelperTests.AnonymousClient_ProtectedEndpoint_Returns401` |
| | Zwei Benutzer sind unterscheidbar | `TestUserHelperTests.TwoUsers_AreDistinguishable` |
| Tests nach REQ-ID filterbar | Tests einer Anforderung ausführen | `TraceabilityTests.EveryTest_HasReqTraitWithValidId` (jeder Test hat einen gültigen `Req`-Trait); Filter manuell geprüft |

Noch offen für REQ-NF-03: Coverage in CI (#15, Spec in `changes/15-ci-coverage/`) und CI aus #7.

### REQ-INS-01

Spec: `changes/38-inserat-erstellen/specs/listings/spec.md` (noch nicht archiviert) · Issue #38 · PR #45
Tests: `backend/Kupido.Tests/ListingsCreateTests.cs`. `dotnet test backend --filter "Req=REQ-INS-01"` → **11 bestanden** (6 Methoden, davon eine Theory mit 6 Fällen).

| Requirement | Szenario | Test(s) |
|---|---|---|
| Inserat erstellen | Inserat mit allen Pflichtfeldern anlegen | `CreateListing_WithAllRequiredFields_Returns201AndPersistsListing` |
| | Pflichtfeld fehlt | `CreateListing_MissingRequiredField_Returns400AndPersistsNothing` (Theory: title, description, price, category, location, condition) |
| | Pflichtfeld ist leer | `CreateListing_WithBlankTitle_Returns400AndPersistsNothing` |
| | Ungültiger Preis | `CreateListing_WithZeroPrice_Returns400AndPersistsNothing` |
| Bis zu fünf Bilder | Fünf Bilder anlegen | `CreateListing_WithFiveImages_Returns201AndPersistsAllImages` |
| | Sechs Bilder anlegen | `CreateListing_WithSixImages_Returns400AndPersistsNothing` |

### REQ-FAV-01

Spec: `openspec/specs/favorites/spec.md` (archiviert aus `changes/archive/2026-12-02-17-favorites-api/`) · Issue #17 · PR #49 (Code), #18 (Spec)
Tests: `backend/Kupido.Tests/Favorites/`. `dotnet test backend --filter "Req=REQ-FAV-01"` → **22 bestanden** (18 Methoden in `FavoritesApiTests` und `FavoriteServiceTests`, davon zwei Theories mit je 3 Fällen).

| Requirement | Szenario | Test(s) |
|---|---|---|
| Inserat merken | Inserat hinzufügen | `FavoritesApiTests.AddFavorite_ExistingListing_Returns204AndAppearsInList` |
| | Inserat doppelt hinzufügen | `FavoritesApiTests.AddFavorite_Twice_Returns204AndAppearsOnce`, `FavoriteServiceTests.AddAsync_Twice_StoresOneFavorite` |
| | Inserat existiert nicht | `FavoritesApiTests.AddFavorite_UnknownListing_Returns404ProblemDetails`, `FavoriteServiceTests.AddAsync_UnknownListing_ReturnsListingNotFoundAndStoresNothing` |
| Favorit entfernen | Favorit entfernen | `FavoritesApiTests.RemoveFavorite_Favorited_Returns204AndDisappearsFromList`, `FavoritesApiTests.RemoveFavorite_ExistingButNotFavorited_Returns204` |
| | Favoriten anderer bleiben erhalten | `FavoritesApiTests.RemoveFavorite_ByUserA_KeepsFavoriteOfUserB`, `FavoriteServiceTests.RemoveAsync_RemovesOnlyFavoriteOfCallingUser` |
| | Inserat zum Entfernen existiert nicht | `FavoritesApiTests.RemoveFavorite_UnknownListing_Returns404ProblemDetails`, `FavoriteServiceTests.RemoveAsync_UnknownListing_ReturnsListingNotFound` |
| Eigene Favoritenliste abrufen | Nur eigene Favoriten | `FavoritesApiTests.GetFavorites_ContainsOnlyOwnFavorites` |
| | Paging | `FavoritesApiTests.GetFavorites_Page2WithPageSize2_ReturnsOneOfThree`, `FavoritesApiTests.GetFavorites_InvalidPaging_Returns400` (Theory: `page=0`, `pageSize=0`, `pageSize=101`) |
| Nur für eingeloggte Benutzer | Nicht eingeloggt | `FavoritesApiTests.FavoritesEndpoints_WithoutLogin_Return401` (Theory: PUT, DELETE, GET) |

Zusätzlich ohne eigenes Szenario: `FavoritesApiTests.GetFavorites_NewestFavoriteFirst` (Sortierung), `FavoriteServiceTests.GetPageAsync_MapsListingAndUsesFirstImageAsThumbnail`, `FavoriteServiceTests.GetPageAsync_ListingWithoutImages_HasNoThumbnail` (Abbildung auf das DTO).

Noch offen für REQ-FAV-01: Merken-Button und Seite „Merkliste“ (#19, Spec in `changes/19-favorites-ui/`).

## Offene Punkte

- **Uneinheitliche REQ-ID-Formate:** AGENTS.md verwendet zweistellige Nummern (`REQ-INS-01`), `openspec/config.yaml` dagegen dreistellige Nummern mit anderen Modulkürzeln (`REQ-LISTING-001`). Die Matrix folgt AGENTS.md und den Issue-Titeln (`REQ-SRCH-01` bis `REQ-SRCH-10`).
- **Issue #12 (Auth) hat keine REQ-ID**, und für das Modul `AUTH` gibt es noch keine. Eine ID sollte vergeben werden, bevor PR #44 gemerged wird.
- Für die umgesetzten Changes `38-inserat-erstellen`, `3-frontend-shell`, `6-compose` und `8-demo-data` steht die Archivierung noch aus.
