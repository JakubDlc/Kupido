## Purpose

Gemeinsame Bausteine der Angular-Oberfläche von Kupido, die alle Features verwenden, damit Bedienung und Darstellung einheitlich bleiben.

## ADDED Requirements

### Requirement: Gemeinsame UI-Komponenten (REQ-UI-01)

Kupido SHALL wiederverwendbare Angular-Standalone-Komponenten und Direktiven bereitstellen. Sie MUST die bestehenden Gestaltungstokens verwenden und ab 375 CSS-Pixeln bedienbar sein.

#### Scenario: Aktionen, Formulare und Dialoge per Tastatur

- **GIVEN** ein Feature verwendet die gemeinsamen Buttons, Formularfelder, Dialoge und Toasts
- **WHEN** eine Person die Oberfläche ab 375 CSS-Pixeln per Tastatur bedient
- **THEN** native Formularfelder haben Labels und können mit Fehlermeldungen verknüpft werden
- **AND** deaktivierte und ladende Aktionen lassen sich nicht auslösen
- **AND** der Dialog lässt sich per Escape schließen und gibt den Fokus an den Auslöser zurück
- **AND** der Toast lässt sich schließen

#### Scenario: Karten, Rückmeldungen und Seitennavigation

- **GIVEN** ein Feature zeigt Inseratdaten, Rückmeldungen oder eine Ergebnisliste
- **WHEN** es die gemeinsamen Komponenten verwendet
- **THEN** die Inseratkarte zeigt Titel, Preis in Euro, Ort, Zustand und Bild oder Platzhalter
- **AND** Badges, Lade-, Fehler- und Leerzustände sind durch Text verständlich
- **AND** die Seitennavigation zeigt die aktuelle Seite und verhindert einen Wechsel über die Grenzen hinaus
- **AND** bei null Seiten wird keine Seitennavigation dargestellt

#### Scenario: Entwicklungsübersicht

- **GIVEN** die Anwendung wurde in einer Entwicklungs- oder Produktionskonfiguration gebaut
- **WHEN** die Route `/dev/ui` aufgerufen wird
- **THEN** in der Entwicklung ist die Komponentenübersicht erreichbar und in der Produktion greift die reguläre Fallback-Route
