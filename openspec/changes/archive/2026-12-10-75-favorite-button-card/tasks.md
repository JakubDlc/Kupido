# Tasks

## 1. Karte mit Titel-Link

- [x] 1.1 Test in `shared/ui.spec.ts`: `ui-listing-card` mit `link` rendert den Titel als Link mit passendem `href`; ohne `link` kein Link (bestehende Tests bleiben grün); Test schlägt zunächst fehl
- [x] 1.2 Optionalen Eingang `link` in `UiListingCard` umsetzen (inkl. Link-Styles); Tests aus 1.1 und `ui.spec.ts` sind grün

## 2. Merken-Button auf der Startseite

- [x] 2.1 Tests `it('REQ-FAV-01: ...')` in `home.spec.ts`: Button auf der Karte merkt bzw. entfernt; Klick auf den Button navigiert nicht; Klick auf den Titel öffnet `/listings/<id>`; Gäste werden zu `/login` weitergeleitet; Titel-Link und Button sind eigenständige, nicht verschachtelte fokussierbare Elemente; Tests schlagen zunächst fehl
- [x] 2.2 `home.ts` umbauen: `<a>`-Wrapper entfernen, `[link]` an die Karte, `app-favorite-button` in den Slot; neue und bestehende Tests der Startseite (#36) sind grün (bei angepasstem Test Begründung im PR)

## 3. Abschluss

- [x] 3.1 Im Browser prüfen: Tab erreicht Titel-Link und Merken-Button einzeln, Enter auf dem Titel öffnet die Detailseite, Leertaste/Enter auf dem Button merkt ohne Navigation
- [x] 3.2 `docker compose up` startet; `cd frontend && npm test -- --watch=false` und `dotnet test backend` sind grün

## Workflow follow-up

- Change im selben PR archivieren (`openspec-archive-with-github`), PR mit `Closes #75`, Review durch @JakubDlc.
