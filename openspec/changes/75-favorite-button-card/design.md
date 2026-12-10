# Design

## Context

Startseite `features/home/home.ts` (#36) rendert pro Inserat `<a class="listing-link" [routerLink]="['/listings', id]"><ui-listing-card …/></a>`. `UiListingCard` (`shared/ui.ts`, #4) zeigt den Titel als reinen Text in `<h2>` und hat am Ende einen `<ng-content />`-Slot. `app-favorite-button` (#19) ist eigenständig: liest den Zustand aus `FavoritesService`, leitet Gäste mit `returnUrl` zu `/login` weiter und zeigt Fehler selbst an.

## Goals / Non-Goals

**Goals:**
- Gültiges HTML: kein interaktives Element innerhalb eines Links.
- Button und Titel-Link einzeln fokussierbar, ohne eigenes `tabindex`.

**Non-Goals:**
- Keine Änderung an `FavoriteButton` oder `FavoritesService`.
- Kein neues Aussehen der Karte über den Titel-Link hinaus.

## Decisions

### Link auf den Titel: optionaler Eingang `link` an `UiListingCard`
`UiListingCard` bekommt `readonly link = input<string | readonly unknown[] | null>(null)`. Ist `link` gesetzt, wird der Titel als `<h2><a [routerLink]="link()">{{ title() }}</a></h2>` gerendert, sonst wie bisher als Text. Die Startseite setzt `[link]="['/listings', listing.id]"` und entfernt den `<a>`-Wrapper.
- Alternative: Titel-Link über `<ng-content>` projizieren. Verworfen: Titel wäre doppelt (`title` ist Pflichteingang) bzw. die Karte müsste ihren Titel optional machen.
- Alternative: „Stretched Link“ (Link-Pseudoelement über die ganze Karte, Button mit höherem `z-index`). Verworfen: zusätzliche CSS-Tricks, Textauswahl auf der Karte nicht mehr möglich; die Anforderung verlangt nur Klick auf den Titel.
- Rückwärtskompatibel: `ui-preview` und `ui.spec.ts` setzen `link` nicht und sehen keine Änderung. `RouterLink` wird nur im `@if`-Zweig instanziiert.

### Button im Inhalts-Slot
`<ui-listing-card …><app-favorite-button [listingId]="listing.id" /></ui-listing-card>`. Da kein umgebender Link mehr existiert, navigiert ein Klick auf den Button nicht; kein `stopPropagation`/`preventDefault` nötig.

### Tastatur
Native `<a href>` und `<button>` sind ohne Zusatz in Tab-Reihenfolge (Titel vor Button, DOM-Reihenfolge). Der Test prüft, dass beide als eigenständige, nicht verschachtelte fokussierbare Elemente existieren; die tatsächliche Tab-Reihenfolge wird zusätzlich manuell im Browser geprüft (jsdom simuliert kein Tab).

### Styles
`.listing-link` entfällt in `home.ts`; der Titel-Link bekommt in `UiListingCard` `color: inherit` und Unterstreichung bei Hover/Fokus, sichtbarer Fokusrahmen bleibt erhalten.

## API / Datenbank / Compose

Keine Endpunkte, keine EF-Core-Entitäten oder Migrations, keine Änderung an `docker-compose.yml`.

## Risks / Trade-offs

- [Fläche zum Öffnen der Detailseite wird kleiner (nur Titel statt ganze Karte)] → bewusst so in #75 gewünscht; Stretched Link als mögliche spätere Verbesserung.
- [Änderung am gemeinsamen Design-System] → nur optionaler Eingang, bestehende Verwendungen unverändert; Tests in `ui.spec.ts` bleiben grün.
- [Gäste-Klick auf der Startseite] → `returnUrl` ist `/`; nach Login landet der Benutzer wieder auf der Startseite (Verhalten aus #19).
