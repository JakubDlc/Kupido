# Design

## Context

Auf `main` gibt es das Angular-Gerüst (#3) mit Platzhaltern für `messages` und `messages/:id` und einem Header-Link auf `/messages`, `ApiClient` mit `ApiError` und `notifyOnError` (#5), das Design-System `shared/ui.ts` (#4), `AuthService` mit `token`/`signedIn` und `authGuard` (#12), die Detailseite `features/listings/listing-detail-page` (#41) mit `ListingDetail.sellerId` und als Vorbild `FavoriteButton` (#19).

API (#21, #23, #61), alle mit Login:
- `POST /api/listings/{listingId}/messages` und `POST /api/conversations/{id}/messages`, Body `{ content }` (Pflicht, höchstens 2000 Zeichen), → `201 MessageDto { id, conversationId, senderId, content, sentAt }`. Fehler: 400 (leer, zu lang, eigenes Inserat), 403, 404.
- `GET /api/conversations?page&pageSize` (`pageSize` 1–100, Standard 20) → `PagedResult<ConversationSummaryDto>` `{ items, page, pageSize, totalCount }` mit `{ id, listingId, listingTitle, otherParticipant: { id, displayName | null }, lastMessagePreview, lastMessageAt, hasUnread }`, sortiert nach letzter Nachricht absteigend.
- `GET /api/conversations/{id}` → `ConversationDetailDto { id, listingId, listingTitle, otherParticipant, messages: MessageDto[] }` (älteste zuerst; markiert als gelesen). 403 bzw. 404 als ProblemDetails.

## Goals / Non-Goals

**Goals:**
- Kontaktformular als eigenständige Komponente, die die Detailseite nur einbinden muss.

**Non-Goals:**
- Kein Polling oder WebSocket; aktualisiert wird beim Öffnen/Senden.
- Keine Änderung an `AuthService` oder am Backend.

## Decisions

### Struktur
```
features/messages/
  messages.models.ts           DTO-Typen
  messages.service.ts          alle HTTP-Aufrufe + aktuelle User-Id
  message-composer.ts          Textfeld mit Zeichenzähler (Kontaktformular und Antwort)
  contact-seller-form.ts       <app-contact-seller-form [listingId] [sellerId]>
  inbox-page.ts                Route /messages
  conversation-page.ts         Route /messages/:id
```
API-Aufrufe nur im Service (AGENTS.md). Selektor-Präfix `app-` wie bei den übrigen Feature-Komponenten.

### Aktuelle User-Id
Das Frontend kennt bisher nur das Token. Die Id steht im Claim `sub` des JWT (`JwtTokenService`). `MessagesService.currentUserId` ist ein `computed` über `AuthService.token()`, das den Payload dekodiert (kein zusätzlicher Request, reagiert auf Login/Logout). Nur für die Anzeige (Formular ausblenden, eigene Nachrichten erkennen); die Rechte prüft weiterhin der Server.
- Alternative: `GET /api/auth/me` beim Öffnen. Verworfen: zusätzlicher Request auf jeder Detailseite und Zustand, der beim Logout zurückgesetzt werden müsste.
- Alternative: `userId` in `AuthService` ergänzen. Verworfen: fremdes Feature (#12), nicht im Issue.

### Kontaktformular
- Ist die aktuelle User-Id gleich `sellerId`, wird nichts gerendert. Gäste sehen den Hinweis „Melde dich an, um dem Verkäufer zu schreiben.“ mit Link zu `/login?returnUrl=<aktuelle URL>`.
- Nach Erfolg `router.navigate(['/messages', dto.conversationId])`.
- Clientseitige Prüfung: Text ohne führende/abschließende Leerzeichen nicht leer (spiegelt `[Required]`), `maxlength=2000` am Textfeld, Zähler „n / 2000“ (`aria-live="polite"`).

### Posteingang und Konversation
- Posteingang übernimmt die Sortierung der API (kein Client-Sortieren), `pageSize=20`, Button „Mehr laden“, solange geladene Einträge < `totalCount`; neue Seite wird angehängt.
- `displayName` `null` → „Unbekannter Benutzer“.
- Konversation lädt bei jedem Öffnen neu (`GET` markiert als gelesen); der Posteingang lädt beim Zurücknavigieren ebenfalls neu und ist damit aktuell.
- Eigene Nachrichten rechts und farbig, fremde links. Unterscheidung über `senderId` vs. aktuelle User-Id; zusätzlich Text „Du“/Name für Screenreader.
- Antwort wird nach Erfolg ans Ende der Liste angehängt, das Feld geleert.

### Fehler
Sende-Aufrufe laufen mit `notifyOnError: false`; Formular bzw. Antwortfeld zeigen eine eigene, verständliche Meldung (`ui-alert`) und behalten den Text (REQ-UI-02). Laden von Posteingang/Konversation: 403 → „Du bist an dieser Konversation nicht beteiligt.“, 404 → „Diese Konversation gibt es nicht.“, sonst allgemeine Meldung.

### Zustand und Change Detection
Komponenten halten ihren Zustand in Signals (App läuft ohne zone.js, vgl. #48).

### Guards
`messages` und `messages/:id` bekommen `authGuard` aus #12 (Weiterleitung zu `/login`).

## API / Datenbank / Compose

Keine neuen Endpunkte, keine Entitäten oder Migrations. Keine Änderung an `docker-compose.yml`.

## Risks / Trade-offs

- [JWT-Payload wird ohne Signaturprüfung gelesen] → nur für die Anzeige; manipulierte Tokens scheitern am Server.
- [Eingriff in die Detailseite (#41)] → nur ein zusätzliches Element im Template; Review durch das Inserate-Team.
