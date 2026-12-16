# ui Specification

## Purpose
Gemeinsame Bausteine der Angular-Oberfläche von Kupido, die alle Features verwenden, damit Bedienung und Darstellung einheitlich bleiben.

## Requirements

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

### Requirement: REST als Datenzugriff (REQ-NF-01)

Das Frontend SHALL typisierte REST-Aufrufe über Angular HttpClient und eine konfigurierbare relative API-Basis senden.

#### Scenario: Anfragen mit Query und Nutzdaten

- **GIVEN** die API-Basis ist konfiguriert
- **WHEN** ein Feature GET, POST, PUT, PATCH oder DELETE über den gemeinsamen Client ausführt
- **THEN** verwendet die Anfrage die konfigurierte Basis und überträgt Query-Parameter einschließlich mehrerer Werte
- **AND** POST, PUT und PATCH übertragen JSON oder FormData mit dem passenden Content-Type
- **AND** der Endpunkt bleibt innerhalb der REST-Basis

#### Scenario: JWT bei geschützten API-Aufrufen

- **GIVEN** die bestehende Authentifizierung hat einen Token gespeichert
- **WHEN** eine Anfrage an einen geschützten REST-Endpunkt, einen öffentlichen Auth-Endpunkt oder eine fremde URL geht
- **THEN** hängt der bestehende JWT-Interceptor den Token an API-Anfragen unterhalb der Basis an, mit Ausnahme von Login und Registrierung

### Requirement: Verständliche API-Fehler (REQ-UI-02)

Kupido SHALL HTTP- und Netzwerkfehler mit verständlichen deutschen Meldungen behandeln und die gemeinsame Toast-Komponente verwenden.

#### Scenario: Globale Fehler und Feldfehler

- **GIVEN** eine REST-Anfrage schlägt mit einem HTTP- oder Netzwerkfehler fehl
- **WHEN** der Client den Fehler normalisiert
- **THEN** liefert er Status, sichere deutsche Meldung und bei einer Validierungsantwort gegebenenfalls sichere Feldmeldungen
- **AND** der globale Toast zeigt identische aktive Meldungen einmal an und lässt sich schließen

#### Scenario: Anmeldung mit ungültigen Zugangsdaten

- **GIVEN** die Anmeldung ist für Inline-Fehler konfiguriert
- **WHEN** die API den Anmeldeversuch mit HTTP 401 ablehnt
- **THEN** zeigt das Formular eine deutsche Meldung zu den Zugangsdaten ohne Zugriff auf interne Fehlerdetails
- **AND** die Anmeldeseite bleibt sichtbar und es erscheint kein zusätzlicher Toast

### Requirement: Konsistentes Redesign (REQ-UI-01)

Kupido SHALL Navigation, Suche, Inseratdetails und Inseraterstellung in einem einheitlichen, responsiven Design mit wählbarem Erscheinungsbild (Hell, Dunkel, System) darstellen. API, Authentifizierung, Datenmodell und Fachlogik MUST dabei unverändert bleiben.

#### Scenario: Erscheinungsbild auswählen
- **WHEN** der Benutzer Hell, Dunkel oder System wählt
- **THEN** die Auswahl wird auf die Oberfläche angewendet und lokal gespeichert.

#### Scenario: Marktplatz erkunden
- **WHEN** die Suche dargestellt wird
- **THEN** Filter und Ergebnisbereich sind getrennt angeordnet und die bekannten Suchparameter bleiben erhalten.

#### Scenario: Inserate ansehen und erstellen
- **WHEN** ein Inserat geöffnet oder erstellt wird
- **THEN** Bilder, Informationen und Formularabschnitte sind klar gegliedert und die bestehende Datenverarbeitung bleibt unverändert.

### Requirement: Konsistente Kontoseiten (REQ-UI-01)

Kupido SHALL die Seiten Profil und Meine Inserate im bestehenden Kupido-Design darstellen. API, Authentifizierung, Datenmodell und Fachfunktionen MUST dabei unverändert bleiben.

#### Scenario: Profil darstellen (REQ-USR-01)
- **WHEN** Profildaten geladen sind
- **THEN** werden Identität und editierbare Felder visuell getrennt und die bestehende Validierung bleibt erhalten.

#### Scenario: Eigene Inserate darstellen (REQ-USR-02)
- **WHEN** eigene Inserate geladen sind
- **THEN** zeigen Karten Titel, Preis, Bild/Platzhalter, Status und einen Detail-Link sowie eine Erstellaktion.
- **AND** die Übersicht ist in beiden Themes ab 375 CSS-Pixeln bedienbar.
