# Traceability-Matrix

Anforderung → Issue → Spec-Szenario → Test → PR für Kupido (AP 8.2, Issue #28).
Die Matrix wird bis Projektende gepflegt. Stand: 10. Dezember 2026, `main` nach PR #83.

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

**Kann-Anforderungen** (optionale Erweiterungen über das MVP hinaus) sind in der Spalte *Beschreibung* mit **Kann:** markiert.

**Status-Werte:** `offen` (nur Issue) · `Spec` (Spec gemerged, nicht umgesetzt) · `in Arbeit` (Umsetzungs-PR offen) · `umgesetzt` (Code und Tests auf `main`) · `archiviert` (umgesetzt und Change archiviert, Spec liegt in `openspec/specs/`).

Abkürzungen: `changes/…` steht für `openspec/changes/…`. In der Spalte **Tests** steht **BE** für Backend-Tests (xUnit, Anzahl laut `dotnet test backend --filter "Req=…"`, Theories einzeln gezählt), **FE** für Angular-Unit-Tests (`it('REQ-…')`, `it.each` einzeln gezählt) und **E2E** für Playwright-Tests in `frontend/e2e/` (laufen in CI, nicht in `npm test`).

## Übersicht

| Anforderung | Beschreibung | Issue | Spec + Szenario | Tests | PR | Status |
|---|---|---|---|---|---|---|
| **Auth & Profil** | | | | | | |
| REQ-AUTH-01 | Registrierung | #12 | `changes/implement-authentication/specs/user-auth/spec.md`, Requirement `REQ-AUTH-001 Registrierung` | BE 3 (`AuthTests`, ID `REQ-AUTH-001`) | #44, #47 | umgesetzt (Change nicht archiviert). Tests und Spec nutzen abweichende ID, siehe [Offene Punkte](#offene-punkte). |
| REQ-AUTH-02 | Login und Logout (JWT) | #12, #93 | dieselbe Spec, Requirement `REQ-AUTH-002 Login und Logout` | BE 3 (`AuthTests`), FE 2 (`auth.service.spec.ts`), alle mit ID `REQ-AUTH-002`; dazu BE 1 (`JwtKeyConfigurationTests`, ID `REQ-AUTH-02`, #93: Login ohne Schlüssel in Development) | #44, #47 | umgesetzt (Change nicht archiviert). Abweichende ID. |
| REQ-NF-02 | Sicherheit der Authentifizierung (Passwort-Hash, Token, Guard) | #12, #93 | dieselbe Spec, Requirement `REQ-NF-002 Sicherheit der Authentifizierung`; die drei Requirements haben zusammen 12 Szenarien | BE 4 (`AuthTests` 3, `JwtTokenServiceTests` 1), FE 4 (`auth.guard.spec.ts`, `auth.interceptor.spec.ts`), alle mit ID `REQ-NF-002`; dazu BE 2 (`JwtKeyConfigurationTests`, ID `REQ-NF-02`, #93: gleicher Ersatzschlüssel, kein Start in Production ohne Schlüssel) | #44, #47 | umgesetzt (Change nicht archiviert). Abweichende ID. |
| REQ-USR-01 | Eigenes Profil anzeigen und bearbeiten | #48 | `changes/implement-user-profile/specs/user/spec.md` (2 Requirements, 6 Szenarien) | BE 3 (`UserProfileApiTests`), FE 3 (`profile-page.spec.ts`, `profile.service.spec.ts`) | #63, Fix #78 | umgesetzt (Change nicht archiviert, 16/17 Tasks erledigt) |
| REQ-USR-02 | Meine Inserate anzeigen | #48 | dieselbe Spec | BE 1 (`UserProfileApiTests`), FE 3 (`my-listings-page.spec.ts`, `profile.service.spec.ts`) | #63, Fix #78 | umgesetzt (Change nicht archiviert) |
| **Inserate** | | | | | | |
| REQ-INS-01 | Inserat erstellen (Pflichtfelder, bis zu 5 Bilder, Verkäufer = eingeloggter Benutzer), Formular und Browser-Test | #38, #55, #73, #77 | API: `changes/38-inserat-erstellen/specs/listings/spec.md` (2 Requirements, 6 Szenarien); Verkäufer: `openspec/specs/listings/spec.md` (2 Requirements, 3 Szenarien); Formular: `changes/73-inserat-erstellen/…` (1 Requirement, 4 Szenarien); Browser: `changes/77-e2e-inserat-erstellen/specs/listings/spec.md` (1 Requirement, 3 Szenarien) ([Details](#req-ins-01)) | BE 14 (`ListingsCreateTests`), FE 6 (`listing-create-page.spec.ts`), E2E 1 (`listing-create.spec.ts`) | #45, #57, #74, #79 | #55 archiviert; #38, #73, #77 umgesetzt (Changes nicht archiviert) |
| REQ-INS-02 | Inserat bearbeiten (nur Besitzer) | #39 | `openspec/specs/listings/spec.md`, Requirement `REQ-INS-02 Inserat bearbeiten` (6 Szenarien) | BE 9 (`ListingsUpdateTests`) | #56 | archiviert |
| REQ-INS-03 | Inserat löschen oder als verkauft markieren; Löschen mit Konversationen | #40, #69 | `changes/40-inserat-loeschen/specs/listings/spec.md` (2 Requirements, 10 Szenarien); `changes/69-inserat-mit-konversationen-loeschen/…` (1 Requirement, 2 Szenarien) | BE 12 (`ListingsDeleteTests`) | #60, #70 | umgesetzt (Changes nicht archiviert) |
| REQ-INS-04 | Detailseite eines Inserats | #41 | `changes/41-inserat-detailseite/specs/listings/spec.md` (1 Requirement, 5 Szenarien) | BE 3 (`ListingsDetailTests`), FE 2 (`listing-detail-page.spec.ts`) | #67 | umgesetzt (Change nicht archiviert) |
| **Suche** | | | | | | |
| REQ-SRCH-01 | Suche per Begriff in Titel und Beschreibung | #26 | `changes/suche-filter/specs/search/spec.md`, Requirement `REQ-SEARCH-001 Suche und Paging` (5 Szenarien) | BE 9 (`ListingsSearchTests`, ID `REQ-SEARCH-001`) | #64 (zusammen mit #29–#33) | umgesetzt (Change nicht archiviert). Abweichende ID. |
| REQ-SRCH-02 | Filter nach Kategorie | #29 | `changes/filter-listings-by-category/…` (1 Requirement, 4 Szenarien) | BE 4 (`ListingsCategoryFilterTests`) | #64 | umgesetzt (Change nicht archiviert) |
| REQ-SRCH-03 | Filter nach Preisspanne | #30 | `changes/filter-listings-by-price-range/…` (1 Requirement, 4 Szenarien) | BE 3 (`ListingsPriceRangeFilterTests`) | #64 | umgesetzt (Change nicht archiviert) |
| REQ-SRCH-04 | Filter nach Ort | #31 | `changes/filter-listings-by-location/…` (1 Requirement, 3 Szenarien) | BE 3 (`ListingsLocationFilterTests`) | #64 | umgesetzt (Change nicht archiviert) |
| REQ-SRCH-05 | Filter nach Zustand | #32 | `changes/filter-listings-by-condition/…` (1 Requirement, 3 Szenarien) | BE 3 (`ListingsConditionFilterTests`) | #64 | umgesetzt (Change nicht archiviert) |
| REQ-SRCH-06 | Sortierung (neueste, Preis auf-/absteigend) | #33 | `changes/33-search-sorting/…` (1 Requirement, 5 Szenarien) | BE 4 (`ListingsSortingTests`) | #64 | umgesetzt (Change nicht archiviert) |
| REQ-SRCH-07 | Paging der Ergebnisse | #34 | `changes/34-search-pagination/…` (1 Requirement, 4 Szenarien) | BE 9 (`ListingsPagingTests`) | #65 | umgesetzt (Change nicht archiviert) |
| REQ-SRCH-08 | Filter frei kombinierbar | #35 | `changes/35-combinable-search-filters/…` (1 Requirement, 4 Szenarien) | BE 2 (`ListingsCombinedFiltersTests`) | #66 | umgesetzt (Change nicht archiviert) |
| REQ-SRCH-09 | Startseite mit Liste, Filterleiste, Suchfeld, Sortierung, Pagination | #36 | `changes/36-startseite/…` (1 Requirement, 6 Szenarien) | FE 6 (`home.spec.ts`) | #71 | umgesetzt (Change nicht archiviert) |
| REQ-SRCH-10 | Meldung bei leerem Ergebnis | #37 | `changes/37-empty-result-message/…` (1 Requirement, 1 Szenario) | FE 1 (`home.spec.ts`) | #72 | umgesetzt (Change nicht archiviert) |
| **Nachrichten** | | | | | | |
| REQ-MSG-01 | Verkäufer kontaktieren, antworten, nicht sich selbst schreiben, max. 2000 Zeichen; Kontaktformular auf der Detailseite | #21, #61 (API), #25 (UI) | `openspec/specs/messaging/spec.md`: 5 Requirements, 17 Szenarien (API 11, UI 6) ([Details](#req-msg-01)) | BE 27 (`Messaging/SendMessageTests`, `Messaging/MessagingServiceTests`), FE 16 | Spec: #22, #27; Code: #59, #62, #82 | archiviert |
| REQ-MSG-02 | Posteingang, ungelesen markieren, Konversation öffnen (403 für Fremde); Posteingang-Seite und Konversationsansicht | #23 (API), #25 (UI) | `openspec/specs/messaging/spec.md`: 5 Requirements, 19 Szenarien (API 10, UI 9) ([Details](#req-msg-02)) | BE 22 (`Messaging/InboxTests`, `Messaging/MessagingServiceTests`), FE 16 | Spec: #24, #27; Code: #68, #82 | archiviert |
| REQ-MSG-03 | **Kann:** Ungelesen-Badge im Header (Anzahl Konversationen mit Ungelesenem, ab 10 „9+“); `GET /api/conversations/unread-count` | #91 | `openspec/specs/messaging/spec.md` (archiviert aus `changes/archive/2026-12-16-91-unread-badge-fav-count/`): 2 Requirements, 9 Szenarien (API 4, UI 5) ([Details](#req-msg-03)) | BE 4 (`Messaging/UnreadCountTests`), FE 10 (`unread-count.service.spec.ts` 5, `header.spec.ts` 5) | PR zu #91 | in Arbeit (Change im PR archiviert) |
| **Favoriten** | | | | | | |
| REQ-FAV-01 | Inserat merken, entfernen, eigene Merkliste; Merken-Button (Detailseite und Karte der Startseite) und Seite „Merkliste“ | #17 (API), #19, #75, #81 (UI) | `openspec/specs/favorites/spec.md`: 6 Requirements, 22 Szenarien (API 9, UI 13) ([Details](#req-fav-01)) | BE 22 (`Favorites/FavoritesApiTests`, `Favorites/FavoriteServiceTests`), FE 30 | API: Spec #18, Code #49; UI: Spec #20, Code #76, #80, #83 | archiviert |
| REQ-FAV-02 | **Kann:** Merk-Zähler auf der Detailseite („3 Personen haben das gemerkt“, öffentlich, ohne Namen); `favoriteCount` in `GET /api/listings/{id}` | #91 | `openspec/specs/favorites/spec.md` (archiviert aus `changes/archive/2026-12-16-91-unread-badge-fav-count/`): 2 Requirements, 9 Szenarien (API 4, UI 5) ([Details](#req-fav-02)) | BE 4 (`Favorites/FavoriteCountTests`), FE 6 (`listing-detail-page.spec.ts`) | PR zu #91 | in Arbeit (Change im PR archiviert) |
| **Oberfläche** | | | | | | |
| REQ-UI-01 | Responsiver App-Rahmen; Design-System und gemeinsame Komponenten | #3, #4, #81 | `changes/3-frontend-shell/specs/responsive-shell/spec.md` (1 Requirement, 4 Szenarien); `changes/4-ui-components/specs/ui/spec.md` (1 Requirement, 3 Szenarien); busy-Button aus #81 in `openspec/specs/favorites/spec.md` | FE 9 (`shared/ui.spec.ts` 8, `layout/header/header.spec.ts` 1), E2E 5 (`shell.spec.ts`, `ui-components.spec.ts`) | #10, #54, #83; Redesign #84 (offen) | umgesetzt (Changes `3-…` und `4-…` nicht archiviert); Redesign in Arbeit |
| REQ-UI-02 | Verständliche Fehlermeldungen der API | #5 | `changes/5-api-client/specs/ui/spec.md`, Requirement `Verständliche API-Fehler` | FE 12 (`core/api.spec.ts` 10, `auth.service.spec.ts` 1, `favorites-page.spec.ts` 1), E2E 1 (`api-client.spec.ts`) | #58 | umgesetzt (Change nicht archiviert) |
| **Nichtfunktional** | | | | | | |
| REQ-NF-01 | Frontend greift nur über die REST-API zu | #5 | `changes/5-api-client/specs/ui/spec.md`, Requirement `REST als Datenzugriff`; beide Requirements zusammen 4 Szenarien | FE 3 (`core/api.spec.ts` 2, `auth.interceptor.spec.ts` 1) | #58 | umgesetzt (Change nicht archiviert) |
| REQ-NF-03 | Automatisierte Tests: Testinfrastruktur (AP 8.1a), Coverage in CI (AP 8.1b), Browser-Tests gegen echte API | #13, #7, #15, #77 | `openspec/specs/test-infrastructure/spec.md`: 5 Requirements, 11 Szenarien; CI aus #7: `changes/7-ci-and-rules/specs/devops/spec.md` (1 Requirement für REQ-NF-03, 3 Szenarien); Browser-Tests: `changes/77-e2e-inserat-erstellen/specs/test-infrastructure/spec.md` (1 Requirement, 2 Szenarien) ([Details](#req-nf-03)) | BE 13 (`Infrastructure/*Tests`); 5 Python-Selbsttests (`scripts/test_service_coverage.py`); CI-Läufe aus PR #52 und #79 | Spec: #14, Code: #43, #49; CI: #51; CI-Spec: #16, Code: #52; E2E: #79 | AP 8.1a und AP 8.1b (#15) archiviert; #7 und #77 umgesetzt (Changes nicht archiviert) |
| REQ-NF-04 | Start mit Docker Compose; Demo-Datenvorlage; automatischer Import der Demo-Daten | #6, #8, #90 | `changes/6-compose/specs/devops/spec.md` (1 Requirement, 3 Szenarien), `changes/8-demo-data/specs/demo-fixtures/spec.md` (1 Requirement, 2 Szenarien), `specs/demo-fixtures/spec.md` Requirement „Automatischer Import der Demo-Daten“ (8 Szenarien, #90) | BE 2 (`HealthTests`), BE 8 (`DemoDataSeederTests`, #90), FE 1 (`home.spec.ts`, Platzhalter, #90), `demo/kupido-demo.test.mjs` (2), `scripts/smoke-compose.sh` | #11, #42, #9 | umgesetzt (Changes nicht archiviert; `8-demo-data` 3/4 Tasks) |
| REQ-NF-05 | CI und geschützter Hauptbranch | #7 | `changes/7-ci-and-rules/specs/devops/spec.md`, Requirement `CI und geschützter Hauptbranch` (2 Szenarien) | Nachweis über CI-Läufe (Workflow `.github/workflows/ci.yml`) | #51 | umgesetzt (Change nicht archiviert, 5/7 Tasks; Abnahme des Branch-Schutzes durch den Owner offen) |
| **Doku** | | | | | | |
| – (keine REQ-ID) | Traceability-Matrix (AP 8.2) | #28 | – | – | #46, #50, #53, dieser PR | in Arbeit |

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

#### Coverage in CI (AP 8.1b)

CI aus Issue #7 · PR #51: Job `Backend build and tests` in `.github/workflows/ci.yml` führt `dotnet test` mit Coverlet (`XPlat Code Coverage`) aus; `scripts/service_coverage.py` wertet die Cobertura-Berichte aus und lässt den Check unter **70 %** Zeilenabdeckung der fachlichen Services (`backend/Kupido.Api/Services/`, ohne Interfaces und `JwtTokenService.cs`) fehlschlagen. Das Ergebnis steht in der Job-Zusammenfassung, TRX und Cobertura im Artefakt `backend-test-results`. Spec: `changes/7-ci-and-rules/specs/devops/spec.md` (noch nicht archiviert).

HTML-Bericht aus Issue #15 · PR #52 (Code), #16 (Spec): zusätzlicher Schritt *Build HTML coverage report (REQ-NF-03)* mit ReportGenerator 5.6.1, `coverage-report/index.html` im selben Artefakt, läuft auch nach fehlgeschlagenen Tests. Spec: `openspec/specs/test-infrastructure/spec.md` (archiviert aus `changes/archive/2026-12-03-15-ci-coverage/`).

Tests: `scripts/test_service_coverage.py`, läuft in jedem CI-Lauf. `python3 -B -m unittest discover -s scripts -p 'test_service_coverage.py'` → **5 bestanden**. Die übrigen Szenarien sind über CI-Läufe nachgewiesen.

| Spec | Requirement | Szenario | Nachweis |
|---|---|---|---|
| #15 | Coverage-Bericht im Pull Request | Bericht als Artefakt | Lauf [47127098292](https://github.com/JakubDlc/Kupido/actions/runs/47127098292): `backend-test-results` enthält `coverage-report/index.html`, TRX und Cobertura |
| | | Zusammenfassung sichtbar | Job-Übersicht derselben Läufe: `REQ-NF-03: 79/81 service lines (97.53%), required 70%.` |
| #15 | Mindestabdeckung der Service-Schicht | Ziel erreicht | Lauf [47127942081](https://github.com/JakubDlc/Kupido/actions/runs/47127942081) (finaler Stand von PR #52): alle drei Checks grün; `test_REQ_NF_03_service_threshold` (70 % → bestanden) |
| | | Ziel verfehlt | `test_REQ_NF_03_service_threshold` (60 % → Exit 1, Wert wird genannt) |
| | | Fehlschlagende Tests | Lauf [47127497598](https://github.com/JakubDlc/Kupido/actions/runs/47127497598) mit absichtlich rotem Test (Commit 4ccbc5d, per 7ac3691 zurückgenommen): `Backend build and tests` schlägt fehl, Coverage-Auswertung, HTML-Bericht und Artefakt-Upload laufen trotzdem |
| #7 | Mindestabdeckung der fachlichen Services | Schwelle auswerten | `test_REQ_NF_03_service_threshold`, `test_REQ_NF_03_merge_lines_across_reports` |
| | | Messdaten fehlen | `test_REQ_NF_03_reject_missing_or_invalid_reports`, `test_REQ_NF_03_reject_missing_service` |
| | | Fachliche Service-Schicht fehlt | `test_REQ_NF_03_service_layer_pending_with_valid_report` |

Browser-Tests gegen echte API aus Issue #77 · PR #79: Der Frontend-Job in CI startet die API und führt `npm run test:e2e` (Playwright) aus. Spec: `changes/77-e2e-inserat-erstellen/specs/test-infrastructure/spec.md` (Szenarien *Frontend-Job startet die API*, *API nicht erreichbar*; noch nicht archiviert). Der zugehörige Test `frontend/e2e/listing-create.spec.ts` trägt die ID REQ-INS-01.

Noch offen für REQ-NF-03: Archivierung der Changes `7-ci-and-rules` (wartet laut PR #51 auf die Abnahme des Branch-Schutzes durch den Owner) und `77-e2e-inserat-erstellen`.

### REQ-INS-01

Issues #38 (API), #55 (Verkäufer), #73 (Formular), #77 (Browser-Test) · PRs #45, #57, #74, #79
Tests: `backend/Kupido.Tests/ListingsCreateTests.cs`. `dotnet test backend --filter "Req=REQ-INS-01"` → **14 bestanden** (9 Methoden, davon eine Theory mit 6 Fällen). Dazu 6 Frontend-Tests in `features/listings/listing-create-page.spec.ts` und 1 Playwright-Test in `frontend/e2e/listing-create.spec.ts`.

| Spec | Requirement | Szenario | Test(s) |
|---|---|---|---|
| `changes/38-inserat-erstellen` | Inserat erstellen | Inserat mit allen Pflichtfeldern anlegen | `CreateListing_WithAllRequiredFields_Returns201AndPersistsListing` |
| | | Pflichtfeld fehlt | `CreateListing_MissingRequiredField_Returns400AndPersistsNothing` (Theory: title, description, price, category, location, condition) |
| | | Pflichtfeld ist leer | `CreateListing_WithBlankTitle_Returns400AndPersistsNothing` |
| | | Ungültiger Preis | `CreateListing_WithZeroPrice_Returns400AndPersistsNothing` |
| | Bis zu fünf Bilder | Fünf Bilder anlegen | `CreateListing_WithFiveImages_Returns201AndPersistsAllImages` |
| | | Sechs Bilder anlegen | `CreateListing_WithSixImages_Returns400AndPersistsNothing` |
| `openspec/specs/listings` (#55) | Verkäufer am Inserat | Verkäufer ist der eingeloggte Benutzer | `CreateListing_AsLoggedInUser_SetsSellerToThatUser` |
| | | Mitgeschickte fremde Verkäufer-ID wird ignoriert | `CreateListing_WithForeignSellerIdInBody_IgnoresItAndUsesLoggedInUser` |
| | Anlegen nur mit Anmeldung | Nicht eingeloggt | `CreateListing_WithoutLogin_Returns401AndPersistsNothing` |

Die Szenarien aus `changes/73-inserat-erstellen` (Formular) und `changes/77-e2e-inserat-erstellen` (Browser) sind noch nicht einzeln zugeordnet; das ergänzt der Owner (WojciechMajch) mit der Archivierung.

### REQ-FAV-01

Spec: `openspec/specs/favorites/spec.md` (archiviert aus `changes/archive/2026-12-02-17-favorites-api/`, `…/2026-12-10-19-favorites-ui/`, `…/2026-12-10-75-favorite-button-card/`, `…/2026-12-10-81-busy-button-focus/`) · Issues #17, #19, #75, #81 · PRs #49 (API), #76, #80, #83 (UI); Specs #18, #20
Tests: `backend/Kupido.Tests/Favorites/`. `dotnet test backend --filter "Req=REQ-FAV-01"` → **22 bestanden** (18 Methoden in `FavoritesApiTests` und `FavoriteServiceTests`, davon zwei Theories mit je 3 Fällen). Frontend: **30 Tests** mit `REQ-FAV-01` in `features/favorites/` (22), `features/home/home.spec.ts` (5), `features/listings/listing-detail-page.spec.ts` (2) und `shared/ui.spec.ts` (1).

#### API (#17)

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

#### UI (#19, #75, #81)

Testtitel ohne das Präfix `REQ-FAV-01:`. Dateien unter `frontend/src/app/`.

| Requirement | Szenario | Test(s) |
|---|---|---|
| Merken-Button | Inserat merken | `favorite-button.spec.ts`: *marks a listing that is not yet a favorite*; `favorites.service.spec.ts`: *adds a favorite with PUT* |
| | Merken rückgängig machen | `favorite-button.spec.ts`: *removes a listing that is a favorite*; `favorites.service.spec.ts`: *removes a favorite with DELETE* |
| | Nicht eingeloggt | `favorite-button.spec.ts`: *sends guests to the login page*; `home.spec.ts`: *sends guests to the login page from the card*; `favorites.service.spec.ts`: *does not load anything for guests* |
| | Fehler beim Merken | `favorite-button.spec.ts`: *shows a message and keeps the previous state when the API fails*; `favorites.service.spec.ts`: *rolls back and shows an understandable message when adding fails*, *… when removing fails* |
| | Merken auf der Karte öffnet nicht die Detailseite | `home.spec.ts`: *marks a listing from its card without opening the detail page*, *removes a favorite from its card without opening the detail page* |
| | Titel der Karte öffnet die Detailseite | `home.spec.ts`: *opens the detail page when the card title is clicked*; `ui.spec.ts`: *listing card with a link renders the title as a link to that target* |
| | Tastaturbedienung der Karte | `home.spec.ts`: *title link and button are separate, non-nested keyboard targets* |
| | Fokus bleibt nach dem Umschalten | `favorite-button.spec.ts`: *keeps the focus on the button while and after toggling*; dazu `ui.spec.ts` › *uiButton busy (REQ-UI-01)* |
| | Kein zweiter Aufruf während des Ladens | `favorite-button.spec.ts`: *a click while loading does not send a second request*; dazu `ui.spec.ts` › *uiButton busy (REQ-UI-01)* |
| Seite Merkliste | Merkliste anzeigen | `favorites-page.spec.ts`: *lists the favorites with a link to the detail page*, *shows pagination when there are more than 20 favorites*, *loads the favorites page instead of the placeholder*; `favorites.service.spec.ts`: *loads one page of the favorites list* |
| | Inserat aus Merkliste entfernen | `favorites-page.spec.ts`: *removes a favorite from the list*, *keeps the entry when removing fails*, *goes back one page when the last entry of a page is removed* |
| | Leere Merkliste | `favorites-page.spec.ts`: *shows a hint when the list is empty* |
| | Merkliste ohne Login | `favorites-page.spec.ts` › Route `/favorites`: *sends guests to the login page* |

Zusätzlich ohne eigenes Szenario: `listing-detail-page.spec.ts`: *shows the favorite button for the listing*, *shows no favorite button when the listing does not exist*; `favorites.service.spec.ts`: *loads the ids of all favorites page by page (pageSize 100)*, *forgets the favorites after logout and reloads for the next login*.

### REQ-FAV-02

Kann-Anforderung · Issue #91 · Spec `openspec/specs/favorites/spec.md` (archiviert aus `changes/archive/2026-12-16-91-unread-badge-fav-count/`)
Tests: `dotnet test backend --filter "Req=REQ-FAV-02"` → **4 bestanden** (`Favorites/FavoriteCountTests`). Frontend: **6 Tests** mit `REQ-FAV-02` in `features/listings/listing-detail-page.spec.ts`.

| Requirement | Szenario | Test(s) |
|---|---|---|
| Anzahl der Merkungen im Inserat | Gemerktes Inserat | `FavoriteCountTests.GetListing_FavoritedByTwo_ReturnsCount2ToGuestWithoutNames` |
| | Nicht gemerktes Inserat | `FavoriteCountTests.GetListing_NotFavorited_ReturnsCount0` |
| | Merken und Entfernen ändern die Anzahl | `FavoriteCountTests.GetListing_AfterAddAndRemove_CountFollows` |
| | Merkungen anderer Inserate zählen nicht | `FavoriteCountTests.GetListing_FavoritesOfOtherListings_DoNotCount` |
| Merk-Zähler auf der Detailseite | Mehrere Personen | `listing-detail-page.spec.ts`: *shows how many people saved the listing* |
| | Eine Person | *uses the singular for one person* |
| | Niemand | *shows nothing when nobody saved the listing* |
| | Eigenes Merken | *counts up after saving the listing yourself* |
| | Eigenes Entfernen | *hides the hint after removing your own only favorite* |

Zusätzlich ohne eigenes Szenario: *keeps the count when saving fails* (Rücknahme bei API-Fehler).

### REQ-MSG-01

Spec: `openspec/specs/messaging/spec.md` (archiviert aus `changes/archive/2026-12-09-21-send-message/`, `…/2026-12-09-61-message-max-length/`, `…/2026-12-10-25-messaging-ui/`) · Issues #21, #61, #25 · PRs #59, #62, #82 (Code), #22, #27 (Spec)
Tests: `backend/Kupido.Tests/Messaging/`. `dotnet test backend --filter "Req=REQ-MSG-01"` → **27 bestanden** (23 Methoden in `SendMessageTests` und `MessagingServiceTests`, davon drei Theories mit 3, 2 und 2 Fällen). Frontend: **16 Tests** mit `REQ-MSG-01` in `features/messages/` (14) und `features/listings/listing-detail-page.spec.ts` (2).

| Requirement | Szenario | Test(s) |
|---|---|---|
| Verkäufer kontaktieren | Erste Nachricht zu einem Inserat | `SendMessageTests.SendToListing_FirstMessage_Returns201AndCreatesConversationWithSeller`, `MessagingServiceTests.SendToListing_FirstMessage_CreatesConversationWithSellerFromListing` |
| | Weitere Nachricht zum selben Inserat | `SendMessageTests.SendToListing_SecondMessageFromSameBuyer_AppendsToExistingConversation`, `MessagingServiceTests.SendToListing_ExistingConversation_ReusesIt` |
| | Verschiedene Käufer | `SendMessageTests.SendToListing_DifferentBuyers_GetSeparateConversations` |
| | Inserat existiert nicht | `SendMessageTests.SendToListing_UnknownListing_Returns404ProblemDetails`, `MessagingServiceTests.SendToListing_UnknownListing_ReturnsListingNotFoundAndStoresNothing` |
| Nicht sich selbst schreiben | Verkäufer schreibt an eigenes Inserat | `SendMessageTests.SendToListing_SellerToOwnListing_Returns400AndCreatesNoConversation`, `MessagingServiceTests.SendToListing_SellerToOwnListing_ReturnsOwnListingAndStoresNothing` |
| In bestehender Konversation antworten | Verkäufer antwortet | `SendMessageTests.SendToConversation_SellerReplies_Returns201InSameConversation`, `SendMessageTests.SendToConversation_BuyerWritesAgain_Returns201InSameConversation`, `MessagingServiceTests.SendToConversation_Participant_StoresMessage` (Theory: Käufer, Verkäufer) |
| | Unbeteiligter schreibt in fremde Konversation | `SendMessageTests.SendToConversation_Outsider_Returns403AndStoresNothing`, `MessagingServiceTests.SendToConversation_NotParticipant_ReturnsNotParticipantAndStoresNothing` |
| | Konversation existiert nicht | `SendMessageTests.SendToConversation_UnknownConversation_Returns404ProblemDetails`, `MessagingServiceTests.SendToConversation_UnknownConversation_ReturnsConversationNotFound` |
| Gültige Nachricht und Login | Leere Nachricht | `SendMessageTests.SendToListing_EmptyContent_Returns400AndStoresNothing` (Theory: `""`, `"   "`, `null`), `SendMessageTests.SendToConversation_EmptyContent_Returns400AndStoresNothing` (Theory: `""`, `"   "`) |
| | Zu lange Nachricht | `SendMessageTests.SendToListing_TooLongContent_Returns400AndStoresNothing`, `SendMessageTests.SendToConversation_TooLongContent_Returns400AndStoresNothing`, `SendMessageTests.SendMessage_ExactlyMaxLength_IsStoredOnBothEndpoints` |
| | Nicht eingeloggt | `SendMessageTests.SendToListing_WithoutLogin_Returns401AndStoresNothing`, `SendMessageTests.SendToConversation_WithoutLogin_Returns401AndStoresNothing` |
| Kontaktformular auf der Detailseite | Nachricht senden | `contact-seller-form.spec.ts`: *sends the message and opens the conversation*; `messages.service.spec.ts`: *sends a message to the seller of a listing*; `listing-detail-page.spec.ts`: *shows the contact section on the detail page (guests get a login hint)* |
| | Leere Nachricht | `contact-seller-form.spec.ts`: *does not send an empty message and asks for text* |
| | Zeichenzähler und Grenze | `contact-seller-form.spec.ts`: *counts characters up to the 2000 character limit*, *does not send more than 2000 characters* |
| | Eigenes Inserat | `contact-seller-form.spec.ts`: *shows no form to the seller of the listing* |
| | Nicht eingeloggt | `contact-seller-form.spec.ts`: *shows guests a hint with a login link instead of the form* |
| | Fehler beim Senden | `contact-seller-form.spec.ts`: *shows an understandable error and keeps the text when sending fails*; `messages.service.spec.ts`: *send errors are not shown as a global notice (the form shows its own)* |

Zusätzlich ohne eigenes Szenario: `listing-detail-page.spec.ts`: *shows no contact form when the listing does not exist*; `messages.service.spec.ts`: *reads the current user id from the token and follows logout*. Die Antwort-Tests der Konversationsansicht tragen ebenfalls `REQ-MSG-01` und stehen unter [REQ-MSG-02](#req-msg-02).

### REQ-MSG-02

Spec: `openspec/specs/messaging/spec.md` (archiviert aus `changes/archive/2026-12-09-23-inbox/`, `…/2026-12-10-25-messaging-ui/`) · Issues #23, #25 · PRs #68, #82 (Code), #24, #27 (Spec)
Tests: `backend/Kupido.Tests/Messaging/`. `dotnet test backend --filter "Req=REQ-MSG-02"` → **22 bestanden** (19 Methoden in `InboxTests` und `MessagingServiceTests`, davon zwei Theories mit 3 und 2 Fällen). Frontend: **16 Tests** mit `REQ-MSG-02` in `features/messages/`.

| Requirement | Szenario | Test(s) |
|---|---|---|
| Posteingang abrufen | Eigene Konversationen als Käufer und Verkäufer | `InboxTests.Inbox_ContainsConversationsAsBuyerAndAsSeller`, `InboxTests.Inbox_Item_ShowsListingOtherParticipantAndPreview`, `MessagingServiceTests.GetInbox_MapsEntriesWithPreviewAndDisplayName` |
| | Fremde Konversationen nicht sichtbar | `InboxTests.Inbox_DoesNotContainForeignConversations` |
| | Sortierung nach letzter Nachricht | `InboxTests.Inbox_SortedByLastMessageNewestFirst` |
| | Nicht eingeloggt | `InboxTests.Inbox_WithoutLogin_Returns401` |
| Ungelesene Konversationen markieren | Neue Nachricht vom Gegenüber | `InboxTests.Inbox_MessageFromOtherParty_IsUnreadForRecipient` |
| | Eigene Nachricht | `InboxTests.Inbox_OwnMessage_IsNotUnreadForSender` |
| Konversation öffnen | Öffnen markiert als gelesen | `InboxTests.Open_AsRecipient_ReturnsMessagesChronologicallyAndMarksAsRead`, `MessagingServiceTests.OpenConversation_Participant_MarksAsReadForReaderAndReturnsMessagesInOrder` (Theory: Käufer, Verkäufer) |
| | Lesestatus des Gegenübers bleibt | `InboxTests.Open_AgainBySellerAfterReply_KeepsReplyUnreadForBuyer` |
| | Unbeteiligter öffnet Konversation | `InboxTests.Open_ByOutsider_Returns403AndKeepsReadStatus`, `MessagingServiceTests.OpenConversation_NotParticipant_ReturnsNotParticipantAndMarksNothing` |
| | Konversation existiert nicht | `InboxTests.Open_UnknownConversation_Returns404ProblemDetails`, `MessagingServiceTests.OpenConversation_Unknown_ReturnsNotFoundAndMarksNothing` |
| Posteingang-Seite | Posteingang anzeigen | `inbox-page.spec.ts`: *shows conversations in the order of the API with title, person, preview and time*, *highlights conversations with unread messages*, *loads the inbox instead of the placeholder*; `messages.service.spec.ts`: *loads one page of the inbox* |
| | Weitere Konversationen laden | `inbox-page.spec.ts`: *loads more conversations and appends them* |
| | Gegenüber ohne Namen | `inbox-page.spec.ts`: *shows a neutral name when the other person has no name* |
| | Leerer Posteingang | `inbox-page.spec.ts`: *shows a hint when there are no conversations* |
| | Ohne Login | `inbox-page.spec.ts` › Route `/messages`: *sends guests to the login page* |
| Konversationsansicht | Konversation öffnen | `conversation-page.spec.ts`: *shows the messages in chronological order with listing and person*, *distinguishes own messages from messages of the other person*, *loads the conversation page instead of the placeholder*; `messages.service.spec.ts`: *opens a conversation* |
| | Antworten | `conversation-page.spec.ts`: *appends a reply as own message at the end of the conversation*, *does not send an empty reply*; `messages.service.spec.ts`: *replies in an existing conversation* (alle `REQ-MSG-01`) |
| | Fehler beim Antworten | `conversation-page.spec.ts`: *keeps the reply and shows an understandable error when sending fails* (`REQ-MSG-01`) |
| | Fremde oder unbekannte Konversation | `conversation-page.spec.ts`: *shows an understandable message for a conversation of other people (403)*, *… for an unknown conversation (404)* |

Zusätzlich ohne eigenes Szenario: `InboxTests.Inbox_Page2WithPageSize2_ReturnsOldestOfThree`, `InboxTests.Inbox_InvalidPaging_Returns400` (Theory: `page=0`, `pageSize=0`, `pageSize=101`) (Paging), `InboxTests.Inbox_OtherParticipantWithoutName_HasNullDisplayName`, `InboxTests.Open_WithoutLogin_Returns401AndKeepsReadStatus`; `inbox-page.spec.ts`: *shows an understandable message when the inbox cannot be loaded*; `conversation-page.spec.ts` › Route `/messages/:id`: *sends guests to the login page*.

### REQ-MSG-03

Kann-Anforderung · Issue #91 · Spec `openspec/specs/messaging/spec.md` (archiviert aus `changes/archive/2026-12-16-91-unread-badge-fav-count/`)
Tests: `dotnet test backend --filter "Req=REQ-MSG-03"` → **4 bestanden** (`Messaging/UnreadCountTests`). Frontend: **10 Tests** mit `REQ-MSG-03` in `features/messages/unread-count.service.spec.ts` (5) und `layout/header/header.spec.ts` (5).

| Requirement | Szenario | Test(s) |
|---|---|---|
| Anzahl ungelesener Konversationen abrufen | Mehrere ungelesene Nachrichten in einer Konversation | `UnreadCountTests.UnreadCount_CountsConversationsNotMessages` |
| | Eigene Nachrichten und fremde Konversationen zählen nicht | `UnreadCountTests.UnreadCount_IgnoresOwnMessagesAndForeignConversations` |
| | Öffnen senkt die Anzahl | `UnreadCountTests.UnreadCount_DropsAfterOpeningConversation` |
| | Nicht eingeloggt | `UnreadCountTests.UnreadCount_WithoutLogin_Returns401` |
| Ungelesen-Badge im Header | Ungelesene Konversationen | `header.spec.ts`: *shows the number of unread conversations next to "Nachrichten"*; `unread-count.service.spec.ts`: *loads the number of unread conversations when started for a signed-in user* |
| | Zehn oder mehr | `header.spec.ts`: *shows "9+" from 10 unread conversations* |
| | Nichts ungelesen | `header.spec.ts`: *shows no badge when nothing is unread* |
| | Aktualisierung nach dem Öffnen | `unread-count.service.spec.ts`: *refreshes after a conversation was opened*; `header.spec.ts`: *hides the badge as soon as the count drops to 0* |
| | Gast | `header.spec.ts`: *shows no badge for guests*; `unread-count.service.spec.ts`: *never asks the API for guests and reports 0* |

Zusätzlich ohne eigenes Szenario: `unread-count.service.spec.ts`: *refreshes after navigating and drops to 0 after logout*, *keeps the last value silently when the API fails*. Browser-Check mit `docker compose` (Badge erscheint, verschwindet nach dem Öffnen, mobil im Menü) siehe PR.

## Offene Punkte

- **Abweichende REQ-IDs in Tests und Specs** (nicht geändert, nur aufgelistet). AGENTS.md und die Issue-Titel verwenden zweistellige Nummern; `openspec/config.yaml` schreibt dagegen dreistellige Nummern vor (`REQ-AUTH-001`), daher stammen die Abweichungen. Die Matrix folgt AGENTS.md und den Issue-Titeln. Vor einer Vereinheitlichung muss das Team entscheiden, welches Format gilt.

  | ID im Test | Gemeint (Issue) | Datei(en) | Anzahl | Zuständig |
  |---|---|---|---|---|
  | `REQ-AUTH-001` | REQ-AUTH-01 (#12) | `backend/Kupido.Tests/AuthTests.cs`; Spec `changes/implement-authentication/specs/user-auth/spec.md` | BE 3 | Nail-bsc |
  | `REQ-AUTH-002` | REQ-AUTH-02 (#12) | `backend/Kupido.Tests/AuthTests.cs`, `frontend/src/app/features/auth/auth.service.spec.ts`; dieselbe Spec | BE 3, FE 2 | Nail-bsc |
  | `REQ-NF-002` | REQ-NF-02 (#12) | `backend/Kupido.Tests/AuthTests.cs`, `backend/Kupido.Tests/JwtTokenServiceTests.cs`, `frontend/src/app/features/auth/auth.guard.spec.ts`, `frontend/src/app/features/auth/auth.interceptor.spec.ts`; dieselbe Spec | BE 4, FE 4 | Nail-bsc |
  | `REQ-SEARCH-001` | REQ-SRCH-01 (#26) | `backend/Kupido.Tests/ListingsSearchTests.cs`; Spec `changes/suche-filter/specs/search/spec.md` | BE 9 | JakubDlc |

- **Suche ohne eigene PRs:** REQ-SRCH-01 bis REQ-SRCH-05 (#26, #29–#32) kamen über PR #64 (Sortierung, #33) auf `main`. Die Issues sind geschlossen, aber nicht über `Closes` mit einem eigenen PR verknüpft.
- **Changes ohne Issue-Nummer im Namen:** `implement-authentication` (#12), `implement-user-profile` (#48), `suche-filter` (#26), `filter-listings-by-category` (#29), `filter-listings-by-price-range` (#30), `filter-listings-by-location` (#31), `filter-listings-by-condition` (#32).
- **Archivierung ausstehend** für umgesetzte Changes: `3-frontend-shell`, `4-ui-components`, `5-api-client`, `6-compose`, `7-ci-and-rules` (5/7 Tasks), `8-demo-data` (3/4 Tasks), `33-search-sorting`, `34-search-pagination`, `35-combinable-search-filters`, `36-startseite`, `37-empty-result-message`, `38-inserat-erstellen`, `40-inserat-loeschen`, `41-inserat-detailseite`, `69-inserat-mit-konversationen-loeschen`, `73-inserat-erstellen`, `77-e2e-inserat-erstellen`, `implement-authentication`, `implement-user-profile` (16/17 Tasks), `suche-filter` und die vier `filter-listings-by-*`.
- **Detailabschnitte fehlen** noch für REQ-AUTH-*, REQ-USR-*, REQ-INS-02 bis -04, REQ-SRCH-*, REQ-UI-*, REQ-NF-01, -04 und -05; sie ergänzen die jeweiligen Owner (siehe Anleitung oben).
- **Testanzahl abgeglichen** (10. Dezember 2026, `main` nach PR #83):
  - `dotnet test backend` → **175 bestanden**. Alle 175 sind einer Zeile zugeordnet: AUTH-01 3, AUTH-02 3, NF-02 4, USR-01 3, USR-02 1, INS-01 14, INS-02 9, INS-03 12, INS-04 3, SRCH-01 9, SRCH-02 4, SRCH-03 3, SRCH-04 3, SRCH-05 3, SRCH-06 4, SRCH-07 9, SRCH-08 2, MSG-01 27, MSG-02 22, FAV-01 22, NF-03 13, NF-04 2.
  - `npm test -- --watch=false` → **113 bestanden** in 19 Dateien. Alle 113 tragen eine REQ-ID: AUTH-02 2, NF-02 4, USR-01 3, USR-02 3, INS-01 6, INS-04 2, SRCH-09 6, SRCH-10 1, MSG-01 16, MSG-02 16, FAV-01 30, UI-01 9, UI-02 12, NF-01 3.
  - Nicht in diesen Läufen enthalten: 7 Playwright-Tests in `frontend/e2e/` (UI-01 5, UI-02 1, INS-01 1; laufen im Frontend-Job in CI), 2 Tests in `demo/kupido-demo.test.mjs` (NF-04) und 5 Python-Selbsttests (NF-03).
