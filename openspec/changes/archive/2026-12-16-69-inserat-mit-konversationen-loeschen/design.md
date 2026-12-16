# Design

## Kontext

`ListingService.DeleteAsync` lädt das Inserat, prüft den Besitzer und ruft `Listings.Remove` auf. `Conversations.ListingId` ist ein Fremdschlüssel mit `ON DELETE RESTRICT` (REQ-MSG-01), weil Nachrichten erhalten bleiben sollen. Ein Inserat mit Konversation lässt sich deshalb nicht löschen; PostgreSQL lehnt den `DELETE` ab und EF Core wirft eine `DbUpdateException`, die als 500 endet.

## Entscheidungen

### 409 statt 500

Vor dem Löschen zählt der Service die Konversationen des Inserats. Gibt es mindestens eine, bricht er mit `ListingDeleteStatus.HasConversations` ab, ohne etwas zu ändern. Der Controller bildet das auf `409 Conflict` als `ProblemDetails` ab:

- `title`: „Inserat hat Konversationen."
- `detail`: nennt die Inserat-ID und den Ausweg, das Inserat als verkauft zu markieren.

Damit bekommt der Client eine erklärende Antwort, die Nachrichten bleiben erhalten, und der Fehler taucht nicht mehr als unbehandelte Ausnahme im Log auf.

### Prüfung im Service, Abfrage im Repository

Der Controller enthält keine Logik. Das Repository bekommt `HasConversationsAsync`, das mit `AnyAsync` prüft und damit nur ein `EXISTS` ausführt. Die Prüfung liegt nach der Besitzerprüfung: fremde Inserate bleiben 403, unbekannte 404, unabhängig von Konversationen.

### Kein Soft Delete

Siehe proposal.md: Soft Delete würde Migration und Änderungen an allen Lese-Abfragen erfordern. Die bestehende Spec verlangt, dass ein gelöschtes Inserat nirgends mehr auffindbar ist; das bleibt mit dem harten Löschen ohne Konversationen erfüllt.

### Keine Änderung an der Lösch-Semantik ohne Konversation

Favoriten werden weiterhin per `ON DELETE CASCADE` entfernt. Bestehende Tests (204, kein Datensatz mehr, 404 beim zweiten Versuch) bleiben unverändert gültig.

## Risiken / Trade-offs

- [Ein Verkäufer kann ein Inserat mit Nachrichten nicht mehr löschen] → gewollt: die Nachrichtenhistorie des Käufers bleibt bestehen. Der Hinweis in der Antwort nennt die Verkauft-Markierung als Alternative.
- [Zusätzliche Abfrage pro Löschversuch] → ein `EXISTS` auf einem indizierten Fremdschlüssel, vernachlässigbar.
