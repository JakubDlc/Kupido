# responsive-shell Specification

## Purpose
Der gemeinsame App-Rahmen von Kupido stellt Kopfbereich, Navigation, Hauptinhalt, Fußbereich und Routen für alle Fachmodule ab 375 px Bildschirmbreite bereit.

## Requirements

### Requirement: REQ-UI-01 Einheitlicher responsiver App-Rahmen

Kupido SHALL den gemeinsamen Kopfbereich, Hauptinhalt und Fußbereich ab 375 px Bildschirmbreite benutzbar anzeigen.

#### Scenario: Navigation auf sechs Bildschirmbreiten
- **GIVEN** Kupido wird mit einer Breite von 375, 390, 768, 1024, 1440 oder 1920 px geöffnet
- **WHEN** der App-Rahmen geladen wird
- **THEN** sind Hauptinhalt und Fußbereich sichtbar und die Navigation ist ohne horizontales Scrollen benutzbar

#### Scenario: Mobile Navigation mit Tastatur
- **GIVEN** ein Gast öffnet Kupido bei 375 px Breite
- **WHEN** der Gast das Menü mit der Tastatur öffnet und Escape drückt
- **THEN** schließt sich das Menü und der Fokus kehrt zur Menütaste zurück

#### Scenario: Authentifizierter Navigationszustand
- **GIVEN** die Auth-Integration meldet einen angemeldeten Benutzer
- **WHEN** der gemeinsame Kopfbereich erscheint
- **THEN** erscheinen die Links zu Profil und eigenen Inseraten

#### Scenario: Routen für fachliche Module und unbekannte URLs
- **GIVEN** eine fachliche Route ist vorbereitet oder die URL ist unbekannt
- **WHEN** der Browser die Route direkt öffnet
- **THEN** lädt der App-Rahmen den passenden Seiteninhalt oder eine 404-Ansicht mit Rückweg zur Startseite
