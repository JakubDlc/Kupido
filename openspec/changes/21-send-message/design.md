# Design

## Context

Auf `main` gibt es noch kein Backend. Benötigt werden die User-Entität/JWT aus #12 und die Listing-Entität mit Verkäufer (`SellerId` o. Ä.) aus dem Inserate-Modul. AP 6.1b (Posteingang, Lesestatus) baut auf diesem Datenmodell auf.

## Goals / Non-Goals

**Goals:**
- Datenmodell, das 6.1b ohne Umbau erweitern kann.

**Non-Goals:**
- Kein Lesestatus, keine Sortierung, kein Abrufen von Konversationen (6.1b).

## Decisions

### Endpunkte
| Methode | Route | Erfolg | Fehler |
|---|---|---|---|
| `POST` | `/api/listings/{listingId}/messages` | 201 `MessageDto` | 400, 401, 404 |
| `POST` | `/api/conversations/{conversationId}/messages` | 201 `MessageDto` | 400, 401, 403, 404 |

Request: `SendMessageRequest { Content }`. Antwort: `MessageDto { Id, ConversationId, SenderId, Content, SentAt }`. `Location` zeigt auf die Konversation (`/api/conversations/{id}`, Endpunkt kommt mit 6.1b).
- Zwei Routen: Der Käufer startet über das Inserat (kennt keine Konversations-Id), beide antworten über die Konversation.
- Ein Käufer, der über `POST /api/listings/{id}/messages` schreibt und schon eine Konversation hat, landet in derselben Konversation (Scenario „Weitere Nachricht“).

### Selbstkontakt → 400
Der Verkäufer an das eigene Inserat ist eine ungültige Anfrage (Validierung, AGENTS.md: 400), nicht ein Zugriff auf eine fremde Ressource (403).

### Datenmodell
- `Conversation { Id, ListingId, BuyerId, SellerId, CreatedAt }`, Unique-Index `(ListingId, BuyerId)`. `SellerId` wird beim Anlegen aus dem Inserat übernommen, damit 6.1b ohne Join auf Listings filtern kann.
- `Message { Id, ConversationId, SenderId, Content, SentAt }`, Index `(ConversationId, SentAt)`.
- FKs auf Users/Listings; Löschverhalten bei gelöschtem Inserat: `Restrict` (Nachrichten bleiben erhalten), bis das Inserate-Modul eine Löschregel festlegt.
- Migration `AddMessaging`.
- Parallele erste Nachrichten desselben Käufers: Unique-Verletzung wird abgefangen, danach wird die bestehende Konversation verwendet.

### Schichten
`MessagesController` → `IMessagingService` (Existenz, Teilnehmer-Prüfung, Selbstkontakt, Validierung) → `IConversationRepository`. Benutzer-Id nur aus dem `NameIdentifier`-Claim.

## API / Datenbank / Compose

- Endpunkte siehe Tabelle, Entitäten `Conversation`, `Message`, Migration `AddMessaging`.
- Keine Änderung an `docker-compose.yml`.

## Risks / Trade-offs

- [Listing-Entität ohne Verkäufer-Feld] → Umsetzung blockiert, bis das Inserate-Modul die Entität auf `main` hat.
- [Keine Längenbegrenzung] → Spam/sehr lange Texte möglich; eine Obergrenze kann später als eigene Anforderung ergänzt werden.

## Open Questions

- Maximale Nachrichtenlänge (z. B. 2000 Zeichen)? Kann ohne Änderung des restlichen Designs später ergänzt werden.
