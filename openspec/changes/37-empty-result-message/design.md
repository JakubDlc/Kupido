# Design

## Context

Die Startseite setzt den Antwortzustand aus `GET /api/listings`. Bei einer erfolgreichen Antwort mit `items: []` muss ein leerer Ergebniszustand sichtbar werden.

## Goals / Non-Goals

**Goals:**
- Erfolg mit null Treffern als eigenen UI-Zustand darstellen.
- Keine Fehlermeldung für ein legitimes leeres Ergebnis verwenden.
- Bestehende gemeinsame UI-Komponenten wiederverwenden.

**Non-Goals:**
- Änderung der API oder Suchlogik.
- Neuer Reset- oder Navigationsbutton.

## Decisions

- Die Startseite verwendet `ui-empty` für den Leerzustand.
- Der Zustand wird nur gerendert, wenn Laden beendet und kein Fehler vorliegt.
- Die bestehende Meldung wird als `Keine Inserate gefunden` plus kurzer Erklärung beibehalten.

## Risks / Trade-offs

- [Leere Antwort wird mit Fehler verwechselt] -> Die Template-Reihenfolge prüft zuerst Laden, dann Fehler und erst danach leere Ergebnisse.
