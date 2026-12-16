# demo-fixtures Specification

## Purpose
Kupido stellt für die Entwicklungs- und Demo-Umgebung eine versionierte, reproduzierbare Datenvorlage mit fiktiven Konten, Kategorien und Inseraten bereit (Teilaspekt von REQ-NF-04).

## Requirements

### Requirement: REQ-NF-04 Reproduzierbare Datenvorlage für die Demo

Die Entwicklungs- und Demo-Umgebung SHALL eine getrennte, versionierte Datenvorlage mit fiktiven Konten und österreichischen Kleinanzeigen bereitstellen. Die Vorlage SHALL wiederverwendbare eindeutige Schlüssel und gültige Referenzen verwenden.

#### Scenario: Österreichische Inserate zur Vorbereitung einer Demo prüfen

- **GIVEN** die versionierte Vorlage liegt vor
- **WHEN** der Vorlagentest die Daten einliest
- **THEN** enthält sie zehn fiktive Konten, sechs bis acht Kategorien und 40 bis 60 Inserate in Euro an den vorgesehenen österreichischen Orten

#### Scenario: Referenzen für eine wiederholte Integration prüfen

- **GIVEN** Inserate referenzieren Konten und Kategorien
- **WHEN** der Vorlagentest die Schlüssel und Referenzen prüft
- **THEN** sind alle Schlüssel eindeutig und alle Referenzen gültig
- **AND** die Vorlage enthält keine Zugangsdaten
