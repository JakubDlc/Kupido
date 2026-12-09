# Design

## Context

Siehe `proposal.md` für die Motivation und `specs/search/spec.md` für den API-Vertrag. `GET /api/listings` filtert bereits Suchkriterien serverseitig in einer Datenbankabfrage.

## Goals / Non-Goals

**Goals:**
- Ortsangaben unabhängig von Groß-/Kleinschreibung als Teilstring vergleichen.
- Ortsfilter mit bestehenden Kriterien in derselben Abfrage kombinieren.

**Non-Goals:**
- Geocoding, Koordinaten, Radius- oder Umkreissuche.
- Ortsnormalisierung über externe Dienste, Frontend-UI oder Datenbankmigration.

## Decisions

- `SearchListingsRequest` erhält einen optionalen `Location`-Wert, der unverändert an das Repository weitergereicht und dort getrimmt wird.
- Das Repository verwendet einen case-insensitive Teilstringvergleich und maskiert LIKE-Metazeichen wie bei der bestehenden Textsuche. Damit wird ein eingegebener Ort als Text behandelt und nicht als SQL-LIKE-Muster.
- Der Filter wird vor Trefferzahl und Paging ausgewertet, damit Antwortcounts konsistent bleiben.

## Risks / Trade-offs

- [Kurzangaben können mehrere Orte treffen] → Das ist für Teilangaben beabsichtigt; ein späterer Ortskatalog könnte eine exakte Auswahl ergänzen.
- [LIKE-Metazeichen in der Eingabe] → Die Eingabe wird escaped, sodass `%` und `_` wörtlich behandelt werden.
