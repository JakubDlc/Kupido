# Proposal

## Why

Issue #23 (AP 6.1b). Nach AP 6.1a (#21) können Nachrichten gesendet werden, aber niemand kann sie lesen. REQ-MSG-02 verlangt einen Posteingang mit allen eigenen Konversationen und Lesestatus.

## What Changes

- Eingeloggter Benutzer ruft die Liste aller Konversationen ab, an denen er beteiligt ist (als Käufer oder Verkäufer), sortiert nach der letzten Nachricht (neueste zuerst), mit Paging.
- Konversationen mit ungelesenen Nachrichten sind markiert.
- Öffnen einer Konversation liefert ihre Nachrichten und markiert die Nachrichten des Gegenübers als gelesen.
- Nur Beteiligte sehen eine Konversation; andere erhalten 403. Nicht existierend → 404, nicht eingeloggt → 401.

Betroffene REQ-IDs: REQ-MSG-02 (neu).

## Capabilities

### New Capabilities

### Modified Capabilities
- `messaging`: Ergänzt um Posteingang und Lesestatus (neue Requirements REQ-MSG-02). Die Capability liegt seit #21 (PR #59) in `openspec/specs/messaging/`.

## Impact

- Erweiterung der Entität `Message` um `ReadAt`, Migration `AddMessageReadAt`.
- Neue Endpunkte `GET /api/conversations` und `GET /api/conversations/{conversationId}`.
- Abhängigkeiten: Datenmodell und Endpunkte aus #21 (PR #59) und #61 (PR #62), Benutzername `User.Name` aus #48, Authentifizierung (#12), Testinfrastruktur (#13).

## Außerhalb des Scopes

- Oberfläche – AP 6.1c.
- Löschen oder Archivieren von Konversationen, Suche im Posteingang, Zähler im Header, Echtzeit-Aktualisierung.
