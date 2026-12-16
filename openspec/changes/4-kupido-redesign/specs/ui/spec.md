## ADDED Requirements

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
