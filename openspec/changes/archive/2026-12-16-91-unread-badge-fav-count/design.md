# Design

## Context

Motivation siehe proposal.md. Ausgangslage im Code:

- `GET /api/conversations` (REQ-MSG-02) liefert `HasUnread` pro Konversation, aber nur seitenweise (max. 100). Eine Gesamtzahl daraus müsste alle Seiten laden. „Ungelesen“ heißt laut `ConversationRepository`: eine Nachricht mit `SenderId != userId` und `ReadAt == null`.
- `GET /api/conversations/{id}` markiert beim Öffnen die Nachrichten des Gegenübers als gelesen.
- Die Favoriten-API kennt nur die eigene Merkliste. `Favorite` hat den Schlüssel `(UserId, ListingId)`; `Listing` hat keine Navigation zu `Favorites`.
- `GET /api/listings/{id}` ist öffentlich (`ListingDetailDto`, REQ-INS-04).
- Der Header (`layout/header/`) kennt keine Feature-Services. Den Login-Zustand bekommt er über das Injection-Token `NAVIGATION_SIGNED_IN`, das `app.config.ts` aus dem `AuthService` befüllt.
- `FavoritesService` hält die Ids der eigenen Favoriten und schaltet optimistisch um; bei einem Fehler nimmt er die Änderung zurück.

## Goals / Non-Goals

**Goals:**
- Beide Zahlen mit je einer schlanken Abfrage (COUNT) liefern, ohne Listen zu laden.
- Header bleibt unabhängig von `features/messages/`.
- Merk-Zähler passt sich nach eigenem Umschalten sofort an, ohne weitere Anfrage.

**Non-Goals:**
- Kein Polling, kein Push (siehe proposal.md, Außerhalb des Scopes).
- Keine Zählung auf Startseiten-Karten.

## Decisions

### API

| Methode + Route | Auth | Antwort |
|---|---|---|
| `GET /api/conversations/unread-count` (neu) | ja, sonst 401 | `200 { "count": 2 }` (`UnreadCountDto(int Count)`) |
| `GET /api/listings/{id}` (erweitert) | nein | `ListingDetailDto` + `FavoriteCount` (int) |

- **Eigener Endpunkt statt Feld im Posteingang:** Der Header braucht nur eine Zahl, auf jeder Seite. `PagedResult` um ein Feld zu erweitern würde trotzdem eine Seite Konversationen laden. Die Route `unread-count` kollidiert nicht mit `{conversationId:guid}`.
- **Objekt `{ count }` statt nackter Zahl:** erweiterbar und konsistent mit den übrigen JSON-Antworten.
- **Zählung:** `Conversations.Where(beteiligt).Count(c => c.Messages.Any(m => m.SenderId != userId && m.ReadAt == null))` im `ConversationRepository`. Das ist dieselbe Bedingung wie `HasUnread`, also stimmen Badge und Hervorhebung im Posteingang überein.
- **`FavoriteCount` im Detail-DTO statt eigenem Endpunkt:** Die Detailseite lädt das Inserat ohnehin; ein zweiter Aufruf wäre unnötig. Zählung per `Favorites.CountAsync(f => f.ListingId == id)` in einer neuen Methode `IListingRepository.CountFavoritesAsync`; der Primärschlüssel `(UserId, ListingId)` und der Index auf `ListingId` (FK) decken die Abfrage ab. Alternative „Navigation `Listing.Favorites` + Projektion“ verworfen: bräuchte eine Modelländerung (Migration-Snapshot) für eine einzige Zählung.
- Schichten wie gehabt: Controller → `MessagingService`/`ListingService` → Repository. Keine neue Entität, **keine Migration**.

### Frontend: Badge

- Neuer `UnreadCountService` (`features/messages/unread-count.service.ts`, root) mit `count: Signal<number>` und `refresh()`. `refresh()` fragt nur bei Anmeldung ab, Gäste bekommen 0 ohne Anfrage. Anfragen laufen über ein `Subject` mit `switchMap`, damit eine ältere Antwort keine neuere überschreibt. Fehler werden still ignoriert (`notifyOnError: false`); das Badge behält seinen letzten Wert. Eine Fehlermeldung bei jedem Seitenwechsel wäre lästiger als ein veraltetes Badge.
- **Wann aktualisiert wird:** beim An- und Abmelden (Effekt auf `auth.token()`), nach jedem `NavigationEnd` und nach erfolgreichem `MessagesService.conversation(id)` (das Öffnen markiert als gelesen). Gestartet wird das erst mit `start()`, das die Factory des Tokens aufruft. So lösen Tests anderer Services, die den `UnreadCountService` nur indirekt bekommen, keine Anfragen aus.
- **Header-Anbindung:** neues Token `NAVIGATION_UNREAD_COUNT: Signal<number>` in `navigation-state.ts` (Default `signal(0)`), in `app.config.ts` aus dem `UnreadCountService` befüllt. Der Header zeigt das Badge nur bei `signedIn() && count > 0`, Text `count > 9 ? '9+' : count`.
- **Barrierefreiheit:** Das sichtbare Badge ist `aria-hidden`; im Link steht zusätzlich ein visuell versteckter Text „(3 ungelesen)“, damit Screenreader „Nachrichten (3 ungelesen)“ vorlesen.

### Frontend: Merk-Zähler

- `ListingDetail` bekommt `favoriteCount: number`.
- Die Detailseite rechnet: `others = favoriteCount - (beim Laden selbst gemerkt ? 1 : 0)`, angezeigt wird `others + (jetzt gemerkt ? 1 : 0)`. „Beim Laden selbst gemerkt“ wird einmal festgehalten, sobald Inserat und Favoriten-Ids (`FavoritesService.loaded()`) beide da sind. Bis dahin und für Gäste wird `favoriteCount` unverändert gezeigt.
- Weil `FavoritesService` optimistisch umschaltet und bei Fehlern zurücknimmt, folgt der Zähler automatisch; kein zweiter Aufruf von `GET /api/listings/{id}`. Alternative „nach jedem Umschalten neu laden“ verworfen: zusätzliche Anfrage und kurzes Flackern.
- Text: `1 Person hat das gemerkt` / `n Personen haben das gemerkt`, bei 0 kein Element. Platz: unter dem Merken-Button im Kopfbereich (`.actions`).

### docker-compose

Keine Auswirkungen: keine neuen Services, Ports oder Umgebungsvariablen.

## Risks / Trade-offs

- [Badge veraltet, wenn eine Nachricht eintrifft, während der Benutzer auf derselben Seite bleibt] → Aktualisierung beim nächsten Seitenwechsel; Echtzeit ist bewusst außerhalb des Scopes.
- [Eine Anfrage pro Seitenwechsel für eingeloggte Benutzer] → reine COUNT-Abfrage ohne Daten; vertretbar für ein Schulprojekt.
- [Favoriten-Ids aus einem anderen Tab veraltet → Merk-Zähler um 1 daneben] → betrifft nur den eigenen Anteil und korrigiert sich beim Neuladen der Seite.
- [Eingriff in fremde Features (Header, Detailseite, `ListingDetailDto`)] → im Issue #91 genannt, Review durch Nail-bsc (Header) und WojciechMajch (Detailseite); bestehende Tests bleiben unverändert grün.
