# Proposal

## Why

Issue #19 (AP 6.2b). Die Favoriten-API aus AP 6.2a (#17) ist für Benutzer erst nutzbar, wenn sie Inserate in der Oberfläche merken und ihre Merkliste sehen können (REQ-FAV-01).

## What Changes

- Merken-Button auf der Inserat-Karte und auf der Inserat-Detailseite; zeigt an, ob das Inserat gemerkt ist, und schaltet um.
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
- **Eingriff in fremde Features (hiermit im Issue freigegeben):** Der Merken-Button wird in die Inserat-Karte und die Inserat-Detailseite des Inserate-Moduls eingebunden. Abstimmung mit dem Inserate-Team nötig.
- Abhängigkeiten: Favoriten-API #17, Angular-Gerüst #3, REST-Client/Fehlerbehandlung #5, Login-Zustand aus #12, Inserat-Karte und Detailseite des Inserate-Moduls.

## Annahmen (bitte im Spec-Review bestätigen)

- Nicht eingeloggte Benutzer sehen den Merken-Button; ein Klick führt zur Anmeldung (`/login`).
- `/favorites` ist nur für eingeloggte Benutzer; sonst Weiterleitung zu `/login`.

## Außerhalb des Scopes

- Backend (AP 6.2a).
- Zähler der Favoriten im Header, Sortier- oder Filteroptionen auf der Merkliste.
