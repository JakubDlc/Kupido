## ADDED Requirements

### Requirement: Lokale Demo-Fotos (REQ-NF-04)
Die Demo MUST ausschließlich belegte, passende Fotos lokal ausliefern und Lücken dokumentieren.

#### Scenario: Bildbestand
- **GIVEN** die Demo-Vorlage
- **WHEN** eine Datei referenziert ist
- **THEN** existiert sie eindeutig mit Bildinhalt, Urheber, Quelle und Lizenz

#### Scenario: Neustart
- **GIVEN** eine aktivierte Entwicklungsdemo
- **WHEN** das Backend erneut startet
- **THEN** bleiben URLs und Anzahl stabil und die API liefert die Fotos ohne externe Server

### Requirement: Produktdarstellung (REQ-INS-05)
Angular MUST vorhandene Fotos responsiv über die bestehenden Komponenten darstellen.

#### Scenario: Galerie
- **GIVEN** ein Inserat mit Fotos
- **WHEN** jemand Karte und Detailansicht mobil oder am Desktop öffnet
- **THEN** erscheinen die Fotos unverzerrt mit Alternativtext und die Galerie zeigt jedes Bild vollständig
