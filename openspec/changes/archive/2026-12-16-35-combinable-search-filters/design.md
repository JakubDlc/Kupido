# Design

## Context

Siehe `proposal.md` für die Motivation und `specs/search/spec.md` für den Vertrag. `GET /api/listings` führt vorhandene optionale Suchparameter durch Service und Repository; die Repository-Abfrage baut daraus Filter vor Count, Sortierung und Paging auf.

## Goals / Non-Goals

**Goals:**
- Sicherstellen, dass alle gesetzten Kriterien gleichzeitig gelten.
- Trefferzahl und Seiten anhand der vollständigen Filterbedingung berechnen.

**Non-Goals:**
- Neue Queryparameter oder Änderungen der einzelnen Filtersemantik.
- Frontend-Filterleiste oder Datenbankschemaänderungen.

## Decisions

- Optionale Suchkriterien bleiben einzelne Prädikate derselben Abfrage. Dadurch werden sie als UND verknüpft; ein separates OR-/Union-Verfahren würde Inserate zurückgeben, die nicht alle gesetzten Kriterien erfüllen.
- Count, Sortierung und Paging verwenden dieselbe gefilterte Abfrage. Die bestehenden Integrationstests für Einzelkriterien bleiben bestehen; neue REQ-SRCH-08-Tests prüfen die gemeinsame Anwendung und Ausschlüsse bei nicht passenden Kriterien.
- Nicht gesetzte oder leere optionale Werte bleiben ohne Einschränkung, entsprechend dem Vertrag der jeweiligen Filter.

## Risks / Trade-offs

- [Einzelne Filter funktionieren, aber Kombinationen nicht] → Integrationstests setzen alle Kriterien gleichzeitig und prüfen Treffer, Count und Seiteninhalt.
- [Ungenaue Trefferzahlen bei nachgelagerter Filterung] → Die Tests prüfen, dass Metadaten nur die Ergebnisse nach allen gesetzten Filtern zählen.

## Migration Plan

Keine Datenbankmigration und keine Compose-Anpassung. Die Änderungen bleiben auf der bestehenden Suchroute; bei einem Rollback können neue Tests und nur erforderliche Abfragekorrekturen entfernt werden.
