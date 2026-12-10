# Design

## Context

`UiButton` (`shared/ui.ts`, #4) ist eine Direktive auf `button[uiButton]` mit den Eingängen `variant`, `busy`, `disabled`. Bisher: `'[attr.aria-busy]': 'busy() ? "true" : null'` und `'[disabled]': 'disabled() || busy()'`. Ein Button, der während seines eigenen Click-Handlers `disabled` wird, verliert im Browser den Fokus.

`FavoriteButton` (#19) setzt `[busy]="busy()"` während des API-Aufrufs und `[disabled]="waiting()"`, solange der Merk-Zustand nicht geladen ist. `toggle()` bricht bei `busy()` bereits ab.

## Goals / Non-Goals

**Goals:**
- Button bleibt während `busy` fokussierbar; Fokus bleibt nach Tastatur-Auslösung auf dem Button.
- Während `busy` löst der Button nichts aus: kein Click-Handler des Aufrufers, kein Formular-Submit (Klick oder Enter in einem Eingabefeld).
- Kein Aufrufer muss geändert werden.

**Non-Goals:**
- Verhalten von `disabled` ohne `busy` ändern (bleibt natives `disabled`).

## Decisions

### `aria-disabled` statt `disabled` während `busy`
Host-Bindings:
- `'[disabled]': 'disabled()'`
- `'[attr.aria-busy]': 'busy() ? "true" : null'`
- `'[attr.aria-disabled]': 'busy() && !disabled() ? "true" : null'`

Screenreader melden den Button weiterhin als nicht verfügbar bzw. beschäftigt, der Fokus bleibt erhalten.

### Klicks in `UiButton` abfangen
`UiButton` registriert im Konstruktor per `ElementRef.nativeElement.addEventListener('click', …, { capture: true })` einen Listener. Ist `busy()` gesetzt, ruft er `preventDefault()` und `stopImmediatePropagation()` auf.
- Capture-Phase und Registrierung im Konstruktor: Der Listener läuft vor dem `(click)`-Listener aus dem Template des Aufrufers, der erst nach Erzeugung der Direktive registriert wird. Damit greift `stopImmediatePropagation()` unabhängig von der Reihenfolge der Angular-Listener.
- `preventDefault()` verhindert das Absenden des Formulars bei `type="submit"`. Implizites Absenden per Enter in einem Eingabefeld löst im Browser einen synthetischen Klick auf den Standard-Submit-Button aus; wird dessen Default verhindert, wird das Formular nicht abgeschickt.
- Alternative: `@HostListener('click')`. Verworfen: Reihenfolge relativ zum `(click)` des Aufrufers ist ein Angular-Implementierungsdetail.
- Alternative: Fix nur in `FavoriteButton` (`[busy]` nicht mehr setzen). Verworfen laut Entscheidung im Issue-Kommentar, weil alle `[busy]`-Buttons dasselbe Fokusproblem haben.

### Styles
Selektoren in `ui.css`, die den Ladezustand über `:disabled` gestalten, werden um `[aria-busy="true"]` ergänzt (Cursor `progress`, gedämpfte Darstellung), damit sich das Aussehen nicht ändert.

## Tests

- `ui.spec.ts` (REQ-UI-01): busy-Button ist nicht `disabled`, hat `aria-busy`/`aria-disabled="true"`, bleibt fokussiert, `(click)` des Aufrufers wird nicht ausgelöst, Submit eines Formulars wird nicht ausgelöst; bestehende Assertion `.disabled === true` wird auf diesen Vertrag umgestellt.
- `favorite-button.spec.ts` (REQ-FAV-01): Fokus bleibt nach dem Umschalten; zweiter Klick während des Ladens löst keinen zweiten API-Aufruf aus.
- `listing-create-page.spec.ts` (REQ-INS-01): Assertion `.disabled === true` wird auf `aria-busy`/`aria-disabled` umgestellt; neuer Test: Enter im Formular während des Speicherns löst keinen zweiten `create`-Aufruf aus.

jsdom hat kein Layout und keinen echten Tastatur-Fokuswechsel; die Fokus-Tests prüfen `document.activeElement` nach `focus()` und Klick. Zusätzlich manueller Browser-Check per Tastatur.

## API / Datenbank / Compose

Keine Endpunkte, keine EF-Core-Entitäten oder Migrations, keine Änderung an `docker-compose.yml`.

## Risks / Trade-offs

- [Aufrufer verlassen sich auf `button.disabled` während `busy`] → nur die zwei genannten Tests; Code im Frontend liest `disabled` nicht aus.
- [Aussehen des Ladezustands] → CSS-Selektoren werden ergänzt, Browser-Check.
