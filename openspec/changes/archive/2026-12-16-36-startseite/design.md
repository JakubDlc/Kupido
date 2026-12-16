# Design

## Context

Die Backend-Suche liefert bereits gefilterte, sortierte und paginierte Inserate über `GET /api/listings`. Die Startseite enthält derzeit nur einen Platzhalter für die Übersicht.

## Goals / Non-Goals

**Goals:**
- Inserateliste beim Laden der Startseite anzeigen.
- Alle vorhandenen Suchparameter über eine verständliche Filterleiste kombinieren.
- Sortierung und Pagination mit API-Metadaten verbinden.
- Lade-, Fehler- und Leerzustände bereitstellen.

**Non-Goals:**
- Neue Backend-Suchlogik.
- Änderungen an Datenbank oder API-Vertrag.
- Detailansicht oder Kauf-/Favoritenaktionen.

## Decisions

- Die Startseite verwendet einen dedizierten Frontend-Suchservice, der `ApiClient` kapselt. Komponenten rufen API-Aufrufe nicht direkt auf.
- Filteränderungen werden als vollständige Suchanfrage mit Seite `1` neu geladen, damit die Treffer immer zur aktiven Filterkombination gehören.
- Die bestehende UI-Komponente `ui-listing-card` wird für Karten und `ui-pagination` für die Seitennavigation verwendet.
- Fehler werden über den gemeinsamen Alert-Bereich angezeigt; ein leeres Ergebnis erhält einen eigenen Leerzustand.

## Risks / Trade-offs

- [Viele gleichzeitige Eingaben lösen mehrere Requests aus] -> Eingabe im Suchfeld wird über eine kurze Verzögerung gebündelt, Select- und Preisänderungen werden bei Anwendung ausgelöst.
- [Ungültige Preisbereiche werden an die API gesendet] -> Die UI verhindert Umkehrbereiche oder zeigt eine verständliche Eingabemeldung.
- [Nicht erreichbare API] -> Lade- und Fehlerzustände bleiben über bestehende API-Benachrichtigungen und einen lokalen Text nutzbar.

## Migration Plan

Keine Migration. Die Platzhalterübersicht wird durch die implementierte Startseite ersetzt.
