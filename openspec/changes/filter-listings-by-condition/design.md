# Design

## Context

Siehe `proposal.md` für die Motivation und `specs/search/spec.md` für den API-Vertrag. `GET /api/listings` verarbeitet bestehende Suchkriterien serverseitig.

## Goals / Non-Goals

**Goals:**
- Zustand exakt und ohne Beachtung der Groß-/Kleinschreibung vergleichen.
- Zustandsfilter mit Kategorie, Text, Preis, Ort und Paging kombinieren.

**Non-Goals:**
- Zustandswerte verwalten oder standardisieren.
- Frontend-UI und Datenbankmigration.

## Decisions

- `SearchListingsRequest` erhält einen optionalen `Condition`-Wert, der durch Service und Repository geführt wird.
- Das Repository wendet einen exakten, case-insensitive Vergleich an und maskiert LIKE-Metazeichen, damit sie im Zustandswert wörtlich behandelt werden.
- Leere oder nur aus Whitespace bestehende Werte gelten als nicht gesetzter Filter.

## Risks / Trade-offs

- [Unbekannter Zustand liefert keine Treffer] → Es wird kein zusätzlicher Zustandskatalog eingeführt; zulässige Werte stammen aus den vorhandenen Inseraten.
- [Groß-/Kleinschreibung unterscheidet sich] → Der Vergleich ignoriert sie, damit die Filterauswahl unabhängig von Schreibweise funktioniert.
