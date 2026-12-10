# Design

## Context

Siehe `proposal.md` für die Motivation und `specs/search/spec.md` für den API-Vertrag. `GET /api/listings` filtert bereits vor Count und Paging; die aktuelle Reihenfolge ist `CreatedAt` absteigend und anschließend `Id` aufsteigend.

## Goals / Non-Goals

**Goals:**
- Sortierwerte vor der Datenbankabfrage validieren.
- Für jede Sortieroption eine stabile Reihenfolge garantieren.

**Non-Goals:**
- Sortierauswahl im Angular-Frontend.
- Änderung an `Listing` oder Datenbankschema.

## Decisions

- `SearchListingsRequest` erhält einen optionalen `sort`-Wert. Zulässige Tokens werden ohne Beachtung der Groß-/Kleinschreibung validiert; unbekannte Werte werden als Validierungsfehler mit HTTP 400 behandelt. Eine optionale Zeichenkette wird gegenüber einer unbeschränkten Enum-Bindung bevorzugt, damit nur die spezifizierten Tokens akzeptiert werden.
- Der Service führt den validierten Wert zum Repository. Dort wird die Sortierung nach allen Filtern und vor `Skip`/`Take` angewendet.
- `newest` sortiert nach `CreatedAt` absteigend, dann `Id` aufsteigend. Preissortierungen nutzen den Preis als primäres Kriterium und dieselben sekundären Kriterien (`CreatedAt` absteigend, `Id` aufsteigend), damit Seiten bei gleichen Preisen stabil bleiben.

## Risks / Trade-offs

- [Unbekannter Sortierwert] → Ein HTTP-400-Validierungsfehler macht Tippfehler sichtbar, statt stillschweigend eine andere Sortierung zu liefern.
- [Gleiche Sortierwerte über mehrere Seiten] → Deterministische sekundäre Kriterien verhindern wechselnde Reihenfolgen zwischen Anfragen.

## Migration Plan

Keine Datenbankmigration oder Compose-Anpassung erforderlich. Der optionale Queryparameter erhält einen Standardwert, sodass bestehende Suchanfragen unverändert funktionieren. Ein Rollback kann durch Entfernen des Parameters und der zusätzlichen Sortierzweige erfolgen.
