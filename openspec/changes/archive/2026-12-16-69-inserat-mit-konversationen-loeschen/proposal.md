# Löschen eines Inserats mit Konversationen

## Warum

Issue #69 (REQ-INS-03 AP 4.1): `DELETE /api/listings/{id}` löscht hart. Existiert zu dem Inserat eine Konversation (#21), verweigert der Fremdschlüssel `Conversations.ListingId` (`ON DELETE RESTRICT`) das Löschen. Die API antwortet dann mit 500 statt mit einer sauberen Fehlermeldung; ein Test hat den Fehler bestätigt.

## Was sich ändert

- `DELETE /api/listings/{id}` lehnt das Löschen ab, wenn zu dem Inserat mindestens eine Konversation existiert. Antwort: **409 Conflict** als `ProblemDetails` mit dem Hinweis, das Inserat stattdessen als verkauft zu markieren.
- Inserat, Konversationen und Nachrichten bleiben dabei unverändert erhalten.
- Inserate ohne Konversationen werden weiterhin hart gelöscht (204), inklusive der Favoriten über `ON DELETE CASCADE`.

Betroffene REQ-ID: REQ-INS-03 (Ergänzung).

## Warum 409 und kein Soft Delete

Das Issue nennt Soft Delete als Vorschlag und 409 als Alternative. Ein Soft Delete bräuchte eine neue Spalte samt Migration und müsste jede Lese-Abfrage anpassen (Inserate des Besitzers, Detailseite, Favoriten, Posteingang, spätere Suche), sonst tauchen „gelöschte" Inserate wieder auf. Das widerspricht außerdem der bestehenden Anforderung, dass ein gelöschtes Inserat über keine Abfrage mehr auffindbar ist, und wäre ein eigener Change (Papierkorb/Archiv). Der 409 hält den Fehlerfall klein, erhält die Nachrichten und ändert nur den Löschpfad.

## Auswirkungen

- `backend/Kupido.Api/Controllers/ListingsController.cs`: 409 in der Antwortabbildung.
- `backend/Kupido.Api/Services/ListingService.cs`, `ListingDeleteResult.cs`: neuer Ergebnisstatus, Prüfung vor dem Löschen.
- `backend/Kupido.Api/Repositories/ListingRepository.cs`, `IListingRepository.cs`: `HasConversationsAsync`.
- `backend/Kupido.Tests/ListingsDeleteTests.cs`: Test für das Löschen mit Konversation.
- Keine Datenbankänderung, keine Frontend-Änderung.

## Nicht im Scope

- Soft Delete/Papierkorb, Wiederherstellen gelöschter Inserate.
- Löschen von Konversationen oder Nachrichten (REQ-MSG).
- Änderungen an der Oberfläche.
