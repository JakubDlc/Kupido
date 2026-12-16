# Spec Delta

## Purpose

Definiert die Suche nach Inseraten über den Suchbegriff im Listings-Endpunkt. Das Paging ist in REQ-SRCH-07 beschrieben.

## ADDED Requirements

### Requirement: REQ-SRCH-01 Volltextsuche in Titel und Beschreibung
Der Endpunkt `GET /api/listings` MUST Inserate in Titel und Beschreibung ohne Beachtung der Groß-/Kleinschreibung suchen und die Treffer in `items` liefern. Die Standardreihenfolge ist `CreatedAt` absteigend, bei Gleichstand `Id` aufsteigend.

#### Scenario: Suchbegriff findet Titel und Beschreibung ohne Beachtung der Groß-/Kleinschreibung
- **WHEN** eine Anfrage einen Suchbegriff enthält, der im Titel oder in der Beschreibung eines Inserats vorkommt, auch mit abweichender Groß-/Kleinschreibung
- **THEN** enthält `items` das passende Inserat

#### Scenario: Neueste Inserate zuerst
- **WHEN** mehrere passende Inserate unterschiedliche Erstellungszeitpunkte haben
- **THEN** erscheinen die neuesten Inserate zuerst; bei gleichem Erstellungszeitpunkt entscheidet die aufsteigende `Id`
