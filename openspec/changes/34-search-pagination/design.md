# Design

## Context

Siehe `proposal.md` für die Motivation und `specs/search/spec.md` für den Paging-Vertrag. `GET /api/listings` akzeptiert bereits `page` (Standard 1) und `pageSize` (Standard 20, maximal 50); die Antwort enthält Paging-Metadaten. Die vorhandene Suchabfrage zählt gefilterte Ergebnisse vor dem Paging.

## Goals / Non-Goals

**Goals:**
- Das bestehende Seitenmodell mit stabiler Sortierreihenfolge vertraglich absichern.
- Gesamtzahl und Gesamtseiten aus allen gefilterten Treffern berechnen.

**Non-Goals:**
- Cursor-Paging oder Änderung der aktuellen Grenzwerte.
- Datenmodell- oder Frontendänderungen.

## Decisions

- `page` und `pageSize` bleiben optionale Ganzzahlparameter mit den bestehenden Standardwerten und Validierungsgrenzen. Ein neues Pagingmodell würde bestehende API-Aufrufer unnötig brechen.
- Die Repository-Abfrage wendet zuerst Suchfilter an, zählt anschließend deren Treffer und verwendet dieselbe gefilterte Abfrage für Sortierung und `Skip`/`Take`. So stimmen Metadaten und Seiteninhalt überein.
- Die bestehende deterministische Reihenfolge bleibt erhalten, damit wiederholte Anfragen derselben Seite stabil sind.

## Risks / Trade-offs

- [Hohe Seitennummern] → Leere Seiten bleiben gültig; Metadaten geben weiterhin die tatsächliche Trefferzahl und Seitenanzahl an.
- [Änderungen an Inseraten zwischen zwei Seitenanfragen] → Offset-Paging garantiert keine Momentaufnahme über mehrere HTTP-Anfragen; Cursor-Paging ist außerhalb dieses Issues.

## Migration Plan

Keine Datenbankmigration und keine Compose-Anpassung. Die bestehende API-Signatur bleibt kompatibel; bei einem Rollback können nur die ergänzenden Vertragstests entfernt werden, sofern keine Korrekturen erforderlich waren.
