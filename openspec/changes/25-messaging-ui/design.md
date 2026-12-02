# Design

## Context

Auf `main` gibt es noch kein Frontend. #3 bringt das Gerüst mit Platzhaltern für `messages` und `messages/:id`, #5 den REST-Client und die Fehlerbehandlung. API aus #21 und #23:
- `POST /api/listings/{listingId}/messages`, `POST /api/conversations/{id}/messages` → `MessageDto`
- `GET /api/conversations?page&pageSize` → `PagedResult<ConversationSummaryDto>` (mit `HasUnread`)
- `GET /api/conversations/{id}` → `ConversationDetailDto` (markiert als gelesen)

## Goals / Non-Goals

**Goals:**
- Kontaktformular als eigenständige Komponente, die die Detailseite nur einbinden muss.

**Non-Goals:**
- Kein Polling oder WebSocket; aktualisiert wird beim Öffnen/Senden.

## Decisions

### Struktur
```
features/messages/
  messages.service.ts          alle HTTP-Aufrufe
  contact-seller-form.ts       <kup-contact-seller-form [listingId] [sellerId]>
  inbox-page.ts                Route /messages
  conversation-page.ts         Route /messages/:id
```
API-Aufrufe nur im Service (AGENTS.md).

### Kontaktformular
Sichtbarkeit: Login-Zustand aus #12; ist die aktuelle User-Id gleich `sellerId`, wird nichts gerendert. Nach Erfolg `router.navigate(['/messages', dto.conversationId])`. Client-seitige Pflichtfeld-Validierung (Text nicht leer/nur Leerzeichen) spiegelt die Server-Regel aus #21.

### Posteingang und Konversation
- Posteingang übernimmt die Sortierung der API (kein Client-Sortieren), Paging mit „Mehr laden“.
- Konversation lädt bei jedem Öffnen neu (`GET` markiert als gelesen); dadurch ist der Posteingang beim Zurücknavigieren aktuell, weil er ebenfalls neu lädt.
- Eigene Nachrichten rechts/farbig, fremde links – Unterscheidung über `SenderId` vs. aktuelle User-Id.
- Antwort wird nach Erfolg ans Ende der Liste angehängt.

### Fehler
Fehler laufen über die zentrale Fehlerbehandlung aus #5; die Seiten zeigen die Meldung im Inhaltsbereich. Bei Fehler im Formular bleibt der Text im Eingabefeld.

### Guards
`messages` und `messages/:id` bekommen den Auth-Guard aus #12 (Weiterleitung zu `/login`).

## API / Datenbank / Compose

Keine neuen Endpunkte, keine Entitäten. Keine Änderung an `docker-compose.yml`.

## Risks / Trade-offs

- [Detailseite existiert noch nicht] → Formular ist eigenständig; Einbindung, sobald die Detailseite auf `main` ist.
- [`ConversationId` fehlt in `MessageDto`] → ist in #21 so spezifiziert; bei Abweichung Navigation über den Posteingang.
