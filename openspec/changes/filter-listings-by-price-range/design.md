# Design

## Context

Siehe `proposal.md` für die Motivation und `specs/search/spec.md` für den API-Vertrag. `GET /api/listings` verarbeitet Suchkriterien bereits in einer serverseitigen Datenbankabfrage.

## Goals / Non-Goals

**Goals:**
- Optionale numerische Preisgrenzen in derselben Abfrage anwenden wie vorhandene Suchkriterien.
- Trefferzahl und Paging nur für gefilterte Ergebnisse berechnen.

**Non-Goals:**
- Währungskonvertierung, Preisformatierung oder Frontend-UI.
- Datenbankschema- oder Migrationsänderungen.

## Decisions

- `SearchListingsRequest` erhält nullable `decimal`-Werte `MinPrice` und `MaxPrice`, die durch Service und Repository gereicht werden.
- Das Repository wendet jede vorhandene Grenze mit einem inklusiven Vergleich auf `Listing.Price` an. Das lässt sich in SQL ausführen und erhält die bestehende serverseitige Filter-/Paging-Reihenfolge.
- Keine besondere Fehlermeldung für umgekehrte Grenzen: die Schnittmenge der beiden Bedingungen liefert dann keine Treffer.

## Risks / Trade-offs

- [Dezimalwerte mit ungültigem Format] → Die automatische Query-Validierung der API weist nicht parsebare Werte als HTTP 400 zurück.
- [Grenzen werden exklusiv interpretiert] → Integrationstests prüfen Inserate genau an beiden Grenzen.
