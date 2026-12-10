# Proposal

## Why

Issue #75 (Folge-Issue zu #19). Der Merken-Button aus #19 gibt es bisher nur auf der Inserat-Detailseite. Benutzer sollen Inserate auch direkt auf der Startseite merken können, ohne erst die Detailseite zu öffnen (REQ-FAV-01).

## What Changes

- Jede Inserat-Karte der Startseite zeigt den Merken-Button (`app-favorite-button` aus #19).
- Umbau der Karte: Bisher ist jede Karte komplett in einen Link (`<a>`) gewickelt. Ein Button in einem Link ist ungültiges HTML, und ein Klick darauf würde zusätzlich zur Detailseite navigieren. Der Link wandert deshalb vom ganzen Wrapper auf den Titel der Karte; die Karte bleibt über den Titel klickbar.
- Titel-Link und Merken-Button sind getrennt per Tastatur (Tab) erreichbar.

Betroffene REQ-IDs: REQ-FAV-01 (geändert: Anforderung „REQ-FAV-01 Merken-Button“ gilt zusätzlich für die Inserat-Karte der Startseite). Keine neuen IDs.

## Capabilities

### New Capabilities

### Modified Capabilities
- `favorites`: Die Anforderung „REQ-FAV-01 Merken-Button“ gilt zusätzlich für die Inserat-Karten der Startseite; neue Scenarios für Navigation (Button navigiert nicht, Titel schon) und Tastaturbedienung.

## Impact

- `frontend/src/app/features/home/home.ts` (Startseite aus #36): Link nicht mehr um die ganze Karte, Button im Inhalts-Slot der Karte. **Eingriff in fremdes Feature, im Issue #75 freigegeben; Review durch @JakubDlc.**
- `frontend/src/app/shared/ui.ts` (`UiListingCard`, Design-System aus #4): neuer optionaler Eingang für das Link-Ziel des Titels. Ohne diesen Eingang bleibt die Karte unverändert (rückwärtskompatibel für `ui-preview` und Tests).
- Bestehende Tests der Startseite (`home.spec.ts`) bleiben grün; keiner prüft derzeit den Link um die ganze Karte.
- Kein Backend, keine API, keine Datenbank, keine Änderung an `docker-compose.yml`.

## Außerhalb des Scopes

- Änderungen am Merken-Button selbst oder am `FavoritesService` (#19).
- Merken-Button auf anderen Listen (z. B. Merkliste, Profil).
- Ganze Karte klickbar per „Stretched Link“ (siehe design.md).
