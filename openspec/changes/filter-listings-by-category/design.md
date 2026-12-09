# Design

## Context

Siehe `proposal.md` für die Motivation und `specs/search/spec.md` für das Verhalten. `GET /api/listings` nimmt derzeit Suchbegriff und Paging entgegen; die Datenbankabfrage filtert bereits serverseitig und nutzt PostgreSQL.

## Goals / Non-Goals

**Goals:**
- Kategorie im bestehenden Suchpfad anwenden, bevor Trefferzahl und Paging berechnet werden.
- Die Kategorie als optionalen Parameter behandeln, ohne Anfragen ohne Filter zu verändern.

**Non-Goals:**
- Neue Kategorie-Entität oder Datenbankmigration.
- Frontend-Änderungen und weitere Suchfilter.

## Decisions

- `SearchListingsRequest` erhält einen optionalen `Category`-Wert; Service und Repository reichen ihn gemeinsam mit dem Suchbegriff weiter.
- Das Repository fügt bei einem nicht-leeren Wert einen exakten, case-insensitive Kategorienvergleich zur bestehenden IQueryable-Abfrage hinzu. Dadurch können Kategorie und Suchbegriff gemeinsam serverseitig angewendet werden und die Trefferzahl bleibt korrekt.
- Die bestehende Sortierung und Paging-Logik bleiben unverändert. Eine clientseitige Filterung wird vermieden, weil sie Counts und Seiten verfälschen würde.

## Risks / Trade-offs

- [Kategorieparameter enthält nur Whitespace] → Der Wert wird wie ein nicht gesetzter Filter behandelt; das bisherige Suchverhalten bleibt erhalten.
- [Kategorie enthält SQL-LIKE-Sonderzeichen] → Der exakte Vergleich muss diese Zeichen maskieren, damit sie nicht als Wildcards gelten.

## Migration Plan

Keine Migration erforderlich. Das API-Feld ist optional und bestehende Clients bleiben kompatibel.
