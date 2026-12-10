# Tasks

## 1. uiButton: busy ohne disabled

- [x] 1.1 Tests in `shared/ui.spec.ts` (REQ-UI-01): busy-Button ist nicht `disabled`, hat `aria-busy="true"` und `aria-disabled="true"`, behält den Fokus nach einem Klick, löst den `(click)`-Handler des Aufrufers nicht aus und schickt ein Formular nicht ab; bestehende Assertion `.disabled === true` auf diesen Vertrag umstellen; Tests schlagen zunächst fehl
- [x] 1.2 `UiButton` umsetzen (`aria-disabled`, Click-Listener in Capture-Phase mit `preventDefault()`/`stopImmediatePropagation()`), Styles in `ui.css` für `[aria-busy=true]` ergänzen; Tests aus 1.1 grün

## 2. Merken-Button

- [x] 2.1 Tests `it('REQ-FAV-01: ...')` in `favorite-button.spec.ts`: Fokus ist nach dem Umschalten noch auf dem Button; Klick während des Ladens löst keinen zweiten API-Aufruf aus
- [x] 2.2 Tests aus 2.1 grün ohne Änderung an `FavoriteButton`

## 3. Formulare

- [x] 3.1 `listing-create-page.spec.ts` (REQ-INS-01, #73): Assertion `.disabled === true` auf `aria-busy`/`aria-disabled` umstellen; neuer Test: Enter im Formular während des Speicherns löst keinen zweiten `create`-Aufruf aus
- [x] 3.2 Alle bestehenden Tests mit `[busy]` (Merkliste, Nachrichten, Posteingang, Inserat anlegen) sind grün

## 4. Abschluss

- [x] 4.1 Im Browser prüfen: Merken per Tastatur (Leertaste und Enter) auf Detailseite und Startseite, Fokus bleibt auf dem Button
- [x] 4.2 `cd frontend && npm test -- --watch=false`, `npm run build` und `dotnet test backend` sind grün

## Workflow follow-up

- Change im selben PR archivieren (`openspec-archive-with-github`), PR mit `Closes #81`, Review durch @FeReiter und @WojciechMajch (wegen #73-Test).
