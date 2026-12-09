# Tasks

## 1. Datenmodell

- [x] 1.1 `Message.ReadAt` und Index ergänzen, Migration `AddMessageReadAt` erzeugen; `dotnet build backend` ist grün und die Migration läuft in der Testdatenbank

## 2. Posteingang

- [x] 2.1 Integrationstests mit `[Trait("Req", "REQ-MSG-02")]`: Konversationen als Käufer und Verkäufer enthalten, fremde nicht enthalten, Sortierung nach letzter Nachricht, ohne Login 401; Tests schlagen zunächst fehl
- [x] 2.2 `GET /api/conversations` mit `ConversationSummaryDto` und Paging umsetzen; Tests aus 2.1 sind grün

## 3. Ungelesen markieren und Öffnen

- [x] 3.1 Integrationstests mit `[Trait("Req", "REQ-MSG-02")]`: Nachricht vom Gegenüber → ungelesen, eigene Nachricht → nicht ungelesen, Öffnen → gelesen und Nachrichten chronologisch, Lesestatus des Gegenübers bleibt, Unbeteiligter → 403 ohne Statusänderung, unbekannte Konversation → 404; Tests schlagen zunächst fehl
- [x] 3.2 `HasUnread` und `GET /api/conversations/{conversationId}` mit Lesestatus-Update umsetzen; Tests aus 3.1 sind grün
- [x] 3.3 Unit-Tests für die neuen Service-Methoden (Teilnehmer-Prüfung, Lesestatus) mit `[Trait("Req", "REQ-MSG-02")]`; Service-Abdeckung ≥ 70 %

## 4. Abschluss

- [ ] 4.1 `docker compose up` startet, `dotnet build backend` und `dotnet test backend` sind grün, `dotnet test backend --filter "Req=REQ-MSG-02"` deckt jedes Scenario ab
