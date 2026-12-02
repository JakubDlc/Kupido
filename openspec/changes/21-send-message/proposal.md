# Proposal

## Why

Issue #21 (AP 6.1a). Kupido wickelt keine Zahlung ab; Käufer und Verkäufer müssen sich direkt abstimmen können. REQ-MSG-01 verlangt, dass ein eingeloggter Benutzer dem Verkäufer eines Inserats schreiben kann.

## What Changes

- Eingeloggter Benutzer schreibt dem Verkäufer eines Inserats eine Nachricht.
- Pro Inserat und Käufer gibt es genau eine Konversation; weitere Nachrichten desselben Käufers zum selben Inserat landen in derselben Konversation.
- Beide Beteiligten (Käufer und Verkäufer) können in einer bestehenden Konversation weitere Nachrichten schreiben.
- Man kann sich nicht selbst schreiben (Verkäufer an eigenes Inserat).
- Nicht eingeloggt → 401, Inserat/Konversation existiert nicht → 404, fremde Konversation → 403, leere Nachricht → 400.

Betroffene REQ-IDs: REQ-MSG-01 (neu).

## Capabilities

### New Capabilities
- `messaging`: Nachrichten zwischen Käufer und Verkäufer zu einem Inserat (Konversationen, Nachrichten).

### Modified Capabilities

## Impact

- Neue EF-Core-Entitäten `Conversation` und `Message`, Migration `AddMessaging`.
- Neue Endpunkte `POST /api/listings/{listingId}/messages` und `POST /api/conversations/{conversationId}/messages`.
- Abhängigkeiten: Authentifizierung (#12), Listing-Entität des Inserate-Moduls (mit Verkäufer), Testinfrastruktur (#13). Fehlt der Login noch, laufen die Tests mit dem Test-User-Helper aus #13.

## Außerhalb des Scopes

- Posteingang, Lesestatus und Konversation öffnen – AP 6.1b.
- Oberfläche – AP 6.1c.
- Anhänge, Benachrichtigungen per E-Mail, Echtzeit-Zustellung, Blockieren von Benutzern.
