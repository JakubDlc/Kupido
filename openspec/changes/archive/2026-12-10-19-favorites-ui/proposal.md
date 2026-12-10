# Proposal

## Why

Issue #19 (AP 6.2b). Die Favoriten-API aus AP 6.2a (#17) ist für Benutzer erst nutzbar, wenn sie Inserate in der Oberfläche merken und ihre Merkliste sehen können (REQ-FAV-01).

## What Changes

- Merken-Button auf der Inserat-Detailseite; zeigt an, ob das Inserat gemerkt ist, und schaltet um. Der Button ist eigenständig wiederverwendbar; die Einbindung in die Inserat-Karte der Startseite folgt in #75.
- Seite „Merkliste“ unter `/favorites` mit den eigenen gemerkten Inseraten, Entfernen-Möglichkeit, Leer-Zustand und Paging.
- Fehler der API werden als verständliche Meldung angezeigt (REQ-UI-02).

Betroffene REQ-IDs: REQ-FAV-01 (Oberfläche zur bestehenden Anforderung aus #17).

## Capabilities

### New Capabilities
- `favorites`: Ergänzt um die Oberfläche der Merkliste. Die Capability wird in #17 eingeführt; wird #17 zuerst archiviert, ist diese Delta-Spec eine Ergänzung der bestehenden Capability.

### Modified Capabilities

## Impact

- Neuer Feature-Ordner `frontend/src/app/features/favorites/` (Service, Button-Komponente, Seite).
- Ersetzt den Platzhalter der Route `favorites` aus #3.
- **Eingriff in fremde Features (hiermit im Issue freigegeben):** Der Merken-Button wird in die Inserat-Detailseite (`features/listings/listing-detail-page`, #41) eingebunden.
- **Nicht in diesem Change:** Merken-Button auf der Inserat-Karte (`ui-listing-card` auf der Startseite aus #36). Dort ist jede Karte in ein `<a>` gewickelt; ein Button darin wäre ungültiges HTML. Umsetzung im Folge-Issue #75 (eigener Change, Review durch das Startseiten-Team).
- Abhängigkeiten: Favoriten-API #17, Angular-Gerüst #3, REST-Client/Fehlerbehandlung #5, Design-System #4, Login-Zustand und `authGuard` aus #12, Detailseite #41.

## Annahmen (bitte im Spec-Review bestätigen)

- Nicht eingeloggte Benutzer sehen den Merken-Button; ein Klick führt zur Anmeldung (`/login`).
- `/favorites` ist nur für eingeloggte Benutzer; sonst Weiterleitung zu `/login`.

## Außerhalb des Scopes

- Backend (AP 6.2a).
- Zähler der Favoriten im Header, Sortier- oder Filteroptionen auf der Merkliste.
- Merken-Button auf der Inserat-Karte (→ #75).
