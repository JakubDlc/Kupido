# Tasks

## 1. Backend: Anzahl ungelesener Konversationen (REQ-MSG-03)

- [x] 1.1 Tests zuerst in `backend/Kupido.Tests/Messaging/UnreadCountTests.cs` mit `[Trait("Req", "REQ-MSG-03")]` für alle vier API-Szenarien (mehrere Nachrichten in einer Konversation, eigene/fremde zählen nicht, Öffnen senkt die Anzahl, 401) schreiben und prüfen, dass sie rot sind
- [x] 1.2 `GET /api/conversations/unread-count` umsetzen (`UnreadCountDto`, `IMessagingService.GetUnreadConversationCountAsync`, `IConversationRepository.CountUnreadConversationsAsync`) und prüfen, dass `dotnet test backend --filter "Req=REQ-MSG-03"` grün ist

## 2. Backend: Anzahl der Merkungen im Inserat (REQ-FAV-02)

- [ ] 2.1 Tests zuerst in `backend/Kupido.Tests/Favorites/FavoriteCountTests.cs` mit `[Trait("Req", "REQ-FAV-02")]` für alle vier API-Szenarien (2 Merkungen ohne Namen, 0, Merken/Entfernen, andere Inserate) schreiben und prüfen, dass sie rot sind
- [ ] 2.2 `FavoriteCount` in `ListingDetailDto` ergänzen (`IListingRepository.CountFavoritesAsync`, `ListingService.GetByIdAsync`) und prüfen, dass `dotnet test backend` komplett grün ist (auch `ListingsDetailTests`)

## 3. Frontend: Ungelesen-Badge im Header (REQ-MSG-03)

- [ ] 3.1 Tests zuerst: `unread-count.service.spec.ts` (Abfrage nur eingeloggt, Aktualisierung nach `conversation()`), `header.spec.ts` (Badge „3“, „9+“, kein Badge bei 0 und für Gäste) mit `it('REQ-MSG-03: …')`
- [ ] 3.2 `UnreadCountService`, Token `NAVIGATION_UNREAD_COUNT`, Badge im Header samt Screenreader-Text und Aktualisierung in `MessagesService.conversation()` umsetzen und prüfen, dass `npm test -- --watch=false` grün ist

## 4. Frontend: Merk-Zähler auf der Detailseite (REQ-FAV-02)

- [ ] 4.1 Tests zuerst in `listing-detail-page.spec.ts` mit `it('REQ-FAV-02: …')` für alle fünf UI-Szenarien (3 Personen, 1 Person, 0, eigenes Merken, eigenes Entfernen)
- [ ] 4.2 `favoriteCount` in `ListingDetail` ergänzen, Zähler auf der Detailseite umsetzen und prüfen, dass `npm test -- --watch=false` grün ist

## 5. Doku und Abschluss

- [ ] 5.1 REQ-MSG-03 und REQ-FAV-02 als Kann-Anforderungen in `docs/traceability.md` eintragen (Übersicht und Detailabschnitt mit Szenario → Test) und prüfen, dass die Testanzahlen mit `--filter "Req=…"` übereinstimmen
- [ ] 5.2 Browser-Check mit `docker compose up` (JWT_KEY nur temporär in der Shell gesetzt): Badge erscheint bei ungelesener Nachricht und verschwindet nach dem Öffnen; Merk-Zähler ändert sich beim Merken/Entfernen; als Gast kein Badge
- [ ] 5.3 `dotnet build backend`, `dotnet test backend` und `npm test -- --watch=false` laufen grün

## Workflow follow-up

- Change im selben PR archivieren (`openspec-archive-with-github`).
- PR mit „Closes #91“, Reviewer WojciechMajch (Detailseite) und Nail-bsc (Header); nicht selbst mergen.
