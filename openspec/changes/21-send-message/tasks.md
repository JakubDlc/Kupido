# Tasks

## 1. Datenmodell

- [x] 1.1 Entitäten `Conversation` (Unique `(ListingId, BuyerId)`) und `Message` anlegen, Migration `AddMessaging` erzeugen; `dotnet build backend` ist grün und die Migration läuft in der Testdatenbank

## 2. Verkäufer kontaktieren

- [x] 2.1 Integrationstests mit `[Trait("Req", "REQ-MSG-01")]`: erste Nachricht → 201 und Konversation existiert, zweite Nachricht → gleiche Konversation, Käufer B → eigene Konversation, unbekanntes Inserat → 404, Verkäufer an eigenes Inserat → 400 ohne Konversation; Tests schlagen zunächst fehl
- [x] 2.2 `IConversationRepository`, `IMessagingService` und `POST /api/listings/{listingId}/messages` umsetzen; Tests aus 2.1 sind grün

## 3. Antworten in Konversation

- [ ] 3.1 Integrationstests mit `[Trait("Req", "REQ-MSG-01")]`: Verkäufer antwortet → 201, Unbeteiligter → 403, unbekannte Konversation → 404; Tests schlagen zunächst fehl
- [ ] 3.2 `POST /api/conversations/{conversationId}/messages` umsetzen; Tests aus 3.1 sind grün

## 4. Validierung und Login

- [ ] 4.1 Integrationstests mit `[Trait("Req", "REQ-MSG-01")]`: leere bzw. nur Leerzeichen → 400 ohne Speicherung, ohne Login → 401 auf beiden Endpunkten; Validierung umsetzen; Tests sind grün
- [ ] 4.2 Unit-Tests für `MessagingService` (Selbstkontakt, Teilnehmer-Prüfung, Wiederverwendung der Konversation) mit `[Trait("Req", "REQ-MSG-01")]`; Service-Abdeckung ≥ 70 %

## 5. Abschluss

- [ ] 5.1 `docker compose up` startet, `dotnet build backend` und `dotnet test backend` sind grün, `dotnet test backend --filter "Req=REQ-MSG-01"` deckt jedes Scenario ab
