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

### Requirement: REQ-NF-04 Automatischer Import der Demo-Daten
Ist der Import bewusst aktiviert und läuft das Backend nicht in Production, SHALL es beim Start die Demo-Vorlage einspielen: alle Konten mit dem lokal konfigurierten Demo-Passwort und alle Inserate mit ihrem Verkäufer. Der Import MUST wiederholbar sein, ohne Daten doppelt anzulegen. In Production MUST NOT importiert werden. Das Demo-Passwort MUST NOT im Repository stehen.

#### Scenario: Import bei leerer Datenbank
- **GIVEN** die Datenbank enthält keine Konten und Inserate und der Import ist in Development aktiviert
- **WHEN** das Backend startet
- **THEN** gibt es 10 Konten und 42 Inserate aus der Vorlage
- **AND** jedes Inserat gehört dem Konto aus seinem `sellerKey`, sein Preis ist `priceCents / 100` Euro, seine Kategorie ist der Kategoriename der Vorlage, und es hat keine Bilder

#### Scenario: Zustand passend zum Backend
- **GIVEN** ein Inserat der Vorlage hat den Zustand `like-new`, `very-good`, `good` oder `fair`
- **WHEN** es importiert wird
- **THEN** speichert das System den Zustand als „Wie neu“, „Sehr gut“, „Gut“ bzw. „Gebraucht“

#### Scenario: Zweiter Import
- **GIVEN** die Demo-Daten wurden bereits importiert
- **WHEN** das Backend erneut startet und der Import wieder läuft
- **THEN** bleibt die Anzahl der Konten und Inserate unverändert

#### Scenario: Production
- **GIVEN** das Backend läuft in Production und der Import ist aktiviert
- **WHEN** das Backend startet
- **THEN** importiert es nichts

#### Scenario: Import nicht aktiviert
- **GIVEN** das Backend läuft in Development und der Import ist nicht aktiviert
- **WHEN** das Backend startet
- **THEN** importiert es nichts

#### Scenario: Kein Demo-Passwort konfiguriert
- **GIVEN** der Import ist in Development aktiviert, aber es ist kein Demo-Passwort mit mindestens acht Zeichen konfiguriert
- **WHEN** das Backend startet
- **THEN** importiert es nichts, startet trotzdem und schreibt eine Warnung ins Log

#### Scenario: Login als Demo-User
- **GIVEN** die Demo-Daten wurden mit einem Demo-Passwort importiert
- **WHEN** der Client `POST /api/auth/login` mit der E-Mail-Adresse eines Demo-Kontos und diesem Passwort sendet
- **THEN** antwortet das System mit HTTP 200 und einem JWT

#### Scenario: Inserat ohne Bild auf der Startseite
- **GIVEN** ein Inserat hat keine Bilder
- **WHEN** die Startseite es anzeigt
- **THEN** zeigt die Karte den Platzhalter „Kein Foto verfügbar“
