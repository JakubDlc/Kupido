# Proposal

## Why

Issue #91. Kann-Erweiterung zu Nachrichten und Favoriten. Wer eine neue Nachricht bekommt, merkt das bisher nur, wenn er den Posteingang selbst öffnet. Auf der Detailseite sieht niemand, wie begehrt ein Inserat ist. Beides lässt sich mit kleinen Zählern lösen, ohne neue Daten zu speichern: Lesestatus (REQ-MSG-02) und Favoriten (REQ-FAV-01) gibt es schon.

## What Changes

- **Ungelesen-Badge (REQ-MSG-03, neu, Kann):** Im Header steht bei „Nachrichten“ für eingeloggte Benutzer die Anzahl der Konversationen mit ungelesenen Nachrichten. Das Badge ist ab 1 sichtbar und zeigt ab 10 „9+“. Nach dem Öffnen einer Konversation aktualisiert es sich. Gäste sehen kein Badge.
- **Neuer Endpunkt `GET /api/conversations/unread-count`:** liefert nur die Anzahl, statt den ganzen Posteingang zu laden. `GET /api/conversations` liefert `HasUnread` nur pro Konversation und seitenweise; für eine Gesamtzahl müsste das Frontend alle Seiten laden.
- **Merk-Zähler (REQ-FAV-02, neu, Kann):** Die Detailseite zeigt, wie viele Benutzer das Inserat gemerkt haben („3 Personen haben das gemerkt“, bei 1 „1 Person hat das gemerkt“, bei 0 nichts). Die Zahl ist öffentlich, auch für Gäste, und nennt keine Namen. Nach eigenem Merken oder Entfernen passt sich die Zahl an.
- **`favoriteCount` in `GET /api/listings/{id}`:** neues Feld im Detail-DTO, statt eines eigenen Endpunkts. Die Favoriten-API (`/api/favorites`) bleibt unverändert und liefert weiterhin nur die eigene Merkliste.
- REQ-MSG-03 und REQ-FAV-02 kommen als Kann-Anforderungen in `docs/traceability.md`.

Betroffene REQ-IDs: **neu** REQ-MSG-03, REQ-FAV-02. Bestehende Anforderungen (REQ-MSG-02, REQ-FAV-01, REQ-INS-04) ändern ihr Verhalten nicht; `GET /api/listings/{id}` bekommt nur ein zusätzliches Feld.

## Capabilities

### New Capabilities

### Modified Capabilities
- `messaging`: neue Anforderungen REQ-MSG-03 (API für die Anzahl ungelesener Konversationen, Badge im Header).
- `favorites`: neue Anforderungen REQ-FAV-02 (Anzahl im Inserat-Detail, Anzeige auf der Detailseite).

## Impact

- Backend: `ConversationsController`, `IMessagingService`/`MessagingService`, `IConversationRepository`/`ConversationRepository` (Zählabfrage); `ListingDetailDto`, `ListingService`, `IListingRepository`/`ListingRepository` (Zählabfrage auf `Favorites`). Keine neue Entität, keine Migration.
- Frontend: Header (`layout/header/`, Feature von Nail-bsc) bekommt das Badge über ein neues Injection-Token wie `NAVIGATION_SIGNED_IN`; Detailseite (`features/listings/listing-detail-page`, Feature von WojciechMajch) zeigt den Zähler; `features/messages/` bekommt den Zähl-Service. **Eingriff in fremde Features ist im Issue #91 genannt; Review durch WojciechMajch (Detailseite) und Nail-bsc (Header).**
- `docs/traceability.md`: zwei neue Zeilen.
- Keine Änderung an `docker-compose.yml`.

## Außerhalb des Scopes

- Echtzeit-Aktualisierung (Push, WebSocket, Polling im Hintergrund). Das Badge aktualisiert sich beim Anmelden, beim Seitenwechsel und nach dem Öffnen einer Konversation.
- Anzahl ungelesener **Nachrichten** (gezählt werden Konversationen) und Badges an anderen Stellen (z. B. Merkliste, Browser-Tab-Titel).
- Merk-Zähler auf den Karten der Startseite oder in der Merkliste.
- Namen oder Liste der Benutzer, die ein Inserat gemerkt haben.
