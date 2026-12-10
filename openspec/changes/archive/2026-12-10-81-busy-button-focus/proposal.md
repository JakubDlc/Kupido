# Proposal

## Why

Issue #81 (gefunden beim Browser-Check von #75, PR #80). Wird der Merken-Button per Tastatur (Leertaste/Enter) ausgelöst, verliert er den Fokus: `uiButton` setzt während `busy` das native `disabled`, und ein deaktiviertes Element gibt im Browser den Fokus ab (`document.activeElement` ist danach `<body>`). Wer mit Tab weiter navigiert, beginnt wieder am Seitenanfang. Betroffen sind Inserat-Detailseite (#19) und Inserat-Karte der Startseite (#75), und grundsätzlich jeder Button mit `[busy]`.

## What Changes

- `uiButton` (Design-System `shared/ui.ts`, #4) setzt während `busy` **nicht mehr** das native `disabled`, sondern `aria-busy="true"` und `aria-disabled="true"`. Der Button bleibt fokussierbar.
- `uiButton` ignoriert Klicks während `busy` selbst: `preventDefault()` (verhindert auch das Absenden eines Formulars, auch per Enter in einem Eingabefeld, weil der Browser dabei einen Klick auf den Submit-Button auslöst) und `stopImmediatePropagation()` (Click-Handler des Aufrufers laufen nicht). Kein Aufrufer muss etwas ändern.
- `disabled` (ohne `busy`) bleibt unverändert natives `disabled`.
- Entscheidung laut Issue-Kommentar: Fix in `uiButton`, nicht nur im `FavoriteButton`.

Betroffene REQ-IDs: REQ-FAV-01 (geändert: Anforderung „REQ-FAV-01 Merken-Button“ um Fokus und Schutz vor Doppelaufruf ergänzt), REQ-UI-01 (Verhalten von `uiButton`; Scenario „ladende Aktionen lassen sich nicht auslösen“ aus #4 bleibt erfüllt). Keine neuen IDs.

## Capabilities

### New Capabilities

### Modified Capabilities
- `favorites`: Anforderung „REQ-FAV-01 Merken-Button“ bekommt Scenarios „Fokus bleibt nach dem Umschalten“ und „Kein zweiter Aufruf während des Ladens“.

Die UI-Anforderung REQ-UI-01 liegt bisher nur im nicht archivierten Change `4-ui-components` und nicht in `openspec/specs/`. Ein eigenes Delta für `ui` würde dort eine zweite, unvollständige Spec anlegen; das geänderte Verhalten von `uiButton` ist daher in `design.md` beschrieben und durch Tests mit `REQ-UI-01` abgedeckt.

## Impact

- `frontend/src/app/shared/ui.ts` (`UiButton`, #4, Design-System von @FeReiter): Host-Bindings und Click-Listener.
- `frontend/src/app/shared/ui.css`: Lade-Stil hängt bisher eventuell an `:disabled`; wird auf `[aria-busy=true]`/`[aria-disabled=true]` erweitert.
- Bestehende Tests, die während `busy` wörtlich `.disabled === true` prüfen, werden auf den neuen Vertrag umgestellt (Freigabe durch @JuuSte):
  - `shared/ui.spec.ts` (#4)
  - `features/listings/listing-create-page.spec.ts` (#73, **fremdes Feature, Review durch @WojciechMajch**)
- Alle anderen Aufrufer mit `[busy]` (Merken-Button, Merkliste, Nachrichten-Composer, Posteingang „Mehr laden“, Inserat anlegen) bleiben unverändert.
- Kein Backend, keine API, keine Datenbank, keine Änderung an `docker-compose.yml`.

## Außerhalb des Scopes

- Weitere Barrierefreiheits-Änderungen an anderen Komponenten.
- Änderungen an `FavoriteButton`, `FavoritesService` oder an Aufrufern von `uiButton`.
