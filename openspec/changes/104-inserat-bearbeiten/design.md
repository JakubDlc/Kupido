# Design

## Betroffene API-Endpunkte

- `GET /api/listings/{id}` (REQ-INS-04): lädt das Inserat für das Formular.
- `PUT /api/listings/{id}` (REQ-INS-02): ersetzt das Inserat; unverändert aus #39.

## EF-Core-Entitäten / Migrationen

Keine.

## docker-compose

Keine Änderung.

## Frontend

- `ListingService.update(id, listing)` ruft `ApiClient.put` mit `notifyOnError: false` auf,
  damit die Seite die Meldung selbst setzt.
- `ListingEditPage` lädt das Inserat über `getById`, liest die Benutzer-ID aus dem Claim `sub`
  des Tokens und zeigt das Formular nur, wenn `sellerId` zur Benutzer-ID passt. Bei einem
  fremden Inserat erscheint „Du darfst nur deine eigenen Inserate bearbeiten.“ und kein
  Formular.
- Das Formular nutzt dieselben Validatoren wie `ListingCreatePage` (Pflichtfelder,
  Längen, Preis 0,01–1.000.000, höchstens 5 Bild-URLs). Bild-URLs dürfen `http(s)://` oder
  bestehende Uploads unter `/api/images/...` sein.
- Beim Absenden wird `PUT /api/listings/{id}` aufgerufen; während des Requests ist der
  Button busy (`aria-busy`, `aria-disabled`), ein zweites Absenden wird verhindert.
- Fehler: 400 mit Feldangaben markiert die Felder, 401/403/404 zeigen verständliche
  Meldungen; die Eingaben bleiben erhalten.
- Nach Erfolg zeigt `NotificationService` „Inserat gespeichert.“ und die App öffnet
  `/listings/{id}`.
- `my-listings-page.html` bekommt pro Karte einen Link „Bearbeiten“ auf
  `/listings/{id}/edit`.

## Tests

- `listing-edit-page.spec.ts` mit `it('REQ-INS-02: ...')` für Laden/Befüllen, Speichern mit
  Navigation und Erfolgsmeldung, fremdes Inserat, ungültiges Formular, 400-Feldfehler,
  401/403/404, 404 beim Laden, Bild-Limit und Busy-Zustand.
- `my-listings-page.spec.ts` prüft den Bearbeiten-Link.
