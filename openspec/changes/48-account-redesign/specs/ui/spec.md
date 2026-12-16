## ADDED Requirements

### Requirement: Konsistente Kontoseiten (REQ-UI-01)

Kupido SHALL die Seiten Profil und Meine Inserate im bestehenden Kupido-Design darstellen. API, Authentifizierung, Datenmodell und Fachfunktionen MUST dabei unverändert bleiben.

#### Scenario: Profil darstellen (REQ-USR-01)
- **WHEN** Profildaten geladen sind
- **THEN** werden Identität und editierbare Felder visuell getrennt und die bestehende Validierung bleibt erhalten.

#### Scenario: Eigene Inserate darstellen (REQ-USR-02)
- **WHEN** eigene Inserate geladen sind
- **THEN** zeigen Karten Titel, Preis, Bild/Platzhalter, Status und einen Detail-Link sowie eine Erstellaktion.
- **AND** die Übersicht ist in beiden Themes ab 375 CSS-Pixeln bedienbar.
