## Warum

Gemeinsame Komponenten für Kupido.

## Was ändert sich

Issue #4. Angular-Standalone-Komponenten, native Form Controls und Dialoge sowie eine nur im Entwicklungsmodus registrierte UI-Übersicht.

## Anforderungen

REQ-UI-01. Die Kürzel UI und NF stehen für Benutzeroberfläche und nichtfunktionale Projektanforderungen gemäß AGENTS.md.

## Außerhalb des Umfangs

Fachliche Features und Datenbankmodell.

## Capabilities

- `ui`

## Akzeptanzkriterien

- Buttons, Karten, Formularfelder, Dialoge, Toasts, Badges, Lade- und Leerzustände, Inseratkarten und Pagination sind als gemeinsame Bausteine nutzbar.
- Die Übersicht demonstriert die Bausteine ab 375 CSS-Pixeln. Native Tastaturbedienung und verständliche Statusmeldungen sind geprüft.
- Die Entwicklungsübersicht ist in `npm start` erreichbar. Der Produktions-Build behandelt die Route wie einen unbekannten Pfad.
