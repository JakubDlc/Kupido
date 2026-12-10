# Proposal

## Why

Issue #37 (`REQ-SRCH-10`) verlangt eine verständliche Meldung, wenn eine Suche keine Inserate liefert. Bestehende Such- und Startseitenlogik muss diesen Zustand explizit abbilden.

## What Changes

- Bei `items` mit leerem Ergebnis wird ein klarer UI-Leerzustand angezeigt.
- Die Meldung unterscheidet sich vom Lade- und Fehlerzustand.
- Ein solcher Zustand wird durch einen REQ-SRCH-10-markierten Angular-Test abgesichert.

## Capabilities

### New Capabilities

- `search`: Verständliche Meldung bei leerem Suchergebnis.

### Modified Capabilities

Keine.

## Impact

- Frontend: Startseiten-Leerzustand und Angular-Test.
- Keine API-, Datenbank- oder Abhängigkeitsänderungen.
