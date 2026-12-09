# Design

## Context

Baut auf #21 (PR #59) auf: `Conversation { Id, ListingId, BuyerId, SellerId, CreatedAt }` und `Message { Id, ConversationId, SenderId, Content (max. 2000, #61), SentAt }`, `MessageDto { Id, ConversationId, SenderId, Content, SentAt }`, `MessagesController` mit `POST /api/conversations/{conversationId}/messages` (`Location: /api/conversations/{id}`), `IMessagingService` und `IConversationRepository`. `User` hat seit #48 ein Feld `Name` (Standard: leer, gesetzt über das Profil).

## Goals / Non-Goals

**Goals:**
- Posteingang in einer Abfrage pro Seite, ohne N+1-Abfragen.

**Non-Goals:**
- Kein Paging innerhalb einer Konversation (Umfang im Schulprojekt klein); kann später ergänzt werden.

## Decisions

### Endpunkte
| Methode | Route | Erfolg | Fehler |
|---|---|---|---|
| `GET` | `/api/conversations?page=1&pageSize=20` | 200 `PagedResult<ConversationSummaryDto>` | 400 bei ungültigem Paging, 401 |
| `GET` | `/api/conversations/{conversationId}` | 200 `ConversationDetailDto` | 401, 403, 404 |

- `ConversationSummaryDto { Id, ListingId, ListingTitle, OtherParticipant { Id, DisplayName }, LastMessagePreview, LastMessageAt, HasUnread }`
- `DisplayName` ist `User.Name` des Gegenübers; ist der Name leer (Profil noch nicht ausgefüllt), ist `DisplayName` `null`. Die E-Mail wird bewusst nicht als Ersatz ausgegeben.
- `LastMessagePreview` sind die ersten 100 Zeichen der letzten Nachricht.
- Paging wie bei den Favoriten: `page ≥ 1`, `1 ≤ pageSize ≤ 100`, sonst 400.
- `ConversationDetailDto { Id, ListingId, ListingTitle, OtherParticipant, Messages: MessageDto[] }`, Nachrichten aufsteigend nach `SentAt`.
- `GET` mit Seiteneffekt (Lesestatus) ist bewusst gewählt: „Konversation öffnen markiert als gelesen“ ist genau die fachliche Vorgabe; ein separates `POST .../read` würde den Client zu zwei Aufrufen zwingen.

### Lesestatus pro Nachricht
`Message.ReadAt` (nullable). Beim Öffnen: `UPDATE Messages SET ReadAt = now WHERE ConversationId = @id AND SenderId <> @me AND ReadAt IS NULL`. `HasUnread` = es existiert eine Nachricht mit `SenderId <> @me AND ReadAt IS NULL`.
- Alternative: `LastReadAt` pro Teilnehmer an der Konversation. Verworfen, weil zwei Spalten (Käufer/Verkäufer) unübersichtlicher sind; pro Nachricht reicht bei zwei Beteiligten.

### Sortierung
`LastMessageAt` wird per Unterabfrage `MAX(SentAt)` ermittelt; Index `(ConversationId, SentAt)` existiert aus #21. Bei gleicher Zeit zusätzlich nach `Id` sortieren, damit Paging stabil ist.

### Reihenfolge der Prüfungen
404 vor 403: zuerst Existenz, dann Teilnahme. Damit ist dokumentiert, dass Ids existierender fremder Konversationen erkennbar sind – im Schulprojekt akzeptiert und so in AGENTS.md vorgesehen (403 für fremde Ressource).

### Schichten
Neuer `ConversationsController` für die beiden `GET`-Routen → `IMessagingService` (aus #21, erweitert) → `IConversationRepository` (aus #21, erweitert). Der Senden-Endpunkt bleibt im `MessagesController`.

## API / Datenbank / Compose

- Endpunkte siehe Tabelle; Spalte `Message.ReadAt` (`DateTimeOffset?`, wie `SentAt`), Index `(ConversationId, SenderId, ReadAt)`, Migration `AddMessageReadAt`.
- Keine Änderung an `docker-compose.yml`.

## Risks / Trade-offs

- [Name nicht gesetzt] → `DisplayName` ist `null`; die Oberfläche (AP 6.1c) zeigt dann einen Platzhalter.
