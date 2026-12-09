# Proposal

## Why

Issue #61 (Nachtrag zu #21 / PR #59, REQ-MSG-01). Nachrichten haben bisher keine Längenbegrenzung; das Design von #21 hatte die Maximallänge als offene Frage gelassen. Ohne Obergrenze sind sehr lange Texte und Spam möglich. Die Grenze sollte ursprünglich noch in PR #59 landen, der war aber bereits gemerged.

## What Changes

- Eine Nachricht darf höchstens 2000 Zeichen lang sein. Längere Nachrichten lehnt die API auf beiden Sende-Endpunkten mit 400 als ProblemDetails ab und speichert nichts.
- Spalte `Messages.Content` wird von `text` auf `varchar(2000)` begrenzt (neue Migration `AddMessageMaxLength`; `AddMessaging` aus #59 bleibt unverändert, weil sie schon auf `main` ist).

Betroffene REQ-IDs: REQ-MSG-01 (Requirement „Gültige Nachricht und Login“ geändert).

## Capabilities

### New Capabilities

### Modified Capabilities

- `messaging`: Requirement „REQ-MSG-01 Gültige Nachricht und Login“ bekommt die Höchstlänge und das Scenario „Zu lange Nachricht“.

## Impact

- `backend/Kupido.Api/`: `Message.MaxContentLength`, `SendMessageRequest` (`[MaxLength]`), `KupidoDbContext` (`HasMaxLength`), Migration `AddMessageMaxLength`.
- `backend/Kupido.Tests/Messaging/SendMessageTests.cs`: Tests mit Trait `Req=REQ-MSG-01`.
- `docker-compose.yml` unverändert.

## Außerhalb des Scopes

- Längenanzeige oder Zeichenzähler in der Oberfläche (AP 6.1c, #25).
- Weitere Spam-Maßnahmen (Rate-Limit, Blockieren).
