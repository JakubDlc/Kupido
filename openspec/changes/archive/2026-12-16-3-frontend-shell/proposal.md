## Warum

Kupido braucht mit Issue #3 eine gemeinsame Angular-Anwendung als Integrationspunkt für alle Fachmodule. Das responsive Layout setzt die bestehende Projektanforderung REQ-UI-01 um.

## Änderungen

Eine gemeinsame Oberfläche stellt Navigation, Kopf- und Fußbereich, Routen und verständliche Platzhalter ab 375 px bereit. Die Oberfläche unterstützt Gast- sowie angemeldete Navigation über einen Integrationspunkt für Auth.

## Capabilities

### New Capabilities

- `responsive-shell`: App-Rahmen und Navigation für das durch AGENTS.md vorgesehene Modul UI.

### Modified Capabilities

## Auswirkungen

Angular 21, Node 24 als reproduzierbare Referenz und Chromium-Tests mit Playwright. Fachliche Logik, Authentifizierung, Komponentenbibliothek und Docker werden in anderen Issues umgesetzt.
