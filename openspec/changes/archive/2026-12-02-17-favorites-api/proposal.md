# Proposal

## Why

Issue #17 (AP 6.2a). Benutzer wollen interessante Inserate wiederfinden, ohne erneut zu suchen. REQ-FAV-01 verlangt eine Merkliste pro Benutzer; diese Change liefert die Backend-API dafür.

## What Changes

- Eingeloggter Benutzer kann ein Inserat zu seinen Favoriten hinzufügen. Erneutes Hinzufügen desselben Inserats ist erlaubt und erzeugt keinen zweiten Eintrag (idempotent).
- Eingeloggter Benutzer kann ein Inserat aus seinen Favoriten entfernen.
- Eingeloggter Benutzer kann seine Favoritenliste mit Paging abrufen; sie enthält nur seine eigenen Favoriten.
- Nicht eingeloggt → 401, Inserat existiert nicht → 404.

Betroffene REQ-IDs: REQ-FAV-01 (neu).

## Capabilities

### New Capabilities
- `favorites`: Merkliste eines Benutzers (Inserate merken, entfernen, abrufen).

### Modified Capabilities

## Impact

- Neue EF-Core-Entität `Favorite` und Migration `AddFavorites`.
- Neue Endpunkte unter `/api/favorites`.
- Abhängigkeiten: Authentifizierung (#12, AP 3.1), Listing-Entität des Inserate-Moduls, Testinfrastruktur (#13). Fehlt der Login noch, laufen die Tests mit dem Test-User-Helper aus #13.

## Außerhalb des Scopes

- Oberfläche (Merken-Button, Seite „Merkliste“) – AP 6.2b.
- Benachrichtigungen bei Preisänderung gemerkter Inserate.
- Sichtbarkeit der Favoriten für andere Benutzer oder Verkäufer.
