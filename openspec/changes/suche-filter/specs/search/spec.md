# Spec Delta

## Purpose

Definiert die Suche nach Inseraten über den Suchbegriff sowie den dazugehörigen Paging-Vertrag für den Listings-Endpunkt.

## ADDED Requirements

### Requirement: REQ-SEARCH-001 Suche und Paging
Der Endpunkt `GET /api/listings` MUST Inserate in Titel und Beschreibung ohne Beachtung der Groß-/Kleinschreibung suchen und paginierte Ergebnisse mit `items`, `page`, `pageSize`, `totalCount` und `totalPages` liefern. Die Standardreihenfolge ist `CreatedAt` absteigend, bei Gleichstand `Id` aufsteigend. Issue #26 (`REQ-SRCH-1`) wird damit abgebildet; Paging berücksichtigt teilweise die angegebene Zuordnung zu `REQ-SRCH-7` (AC-7, AC-8).

#### Scenario: Suchbegriff findet Titel und Beschreibung ohne Beachtung der Groß-/Kleinschreibung
- **WHEN** eine Anfrage einen Suchbegriff enthält, der im Titel oder in der Beschreibung eines Inserats vorkommt, auch mit abweichender Groß-/Kleinschreibung
- **THEN** enthält `items` das passende Inserat

#### Scenario: Paging-Standardwerte
- **WHEN** eine Anfrage keinen Wert für `page` oder `pageSize` enthält
- **THEN** verwendet die Antwort `page=1` und `pageSize=20`

#### Scenario: Angegebene Paging-Parameter
- **WHEN** eine Anfrage gültige positive Ganzzahlen für `page` und `pageSize` bis einschließlich 50 enthält
- **THEN** liefert die Antwort die angeforderten Werte in `page` und `pageSize` und die passenden Ergebnisse in `items`

#### Scenario: Neueste Inserate zuerst
- **WHEN** mehrere passende Inserate unterschiedliche Erstellungszeitpunkte haben
- **THEN** erscheinen die neuesten Inserate zuerst; bei gleichem Erstellungszeitpunkt entscheidet die aufsteigende `Id`

#### Scenario: Ungültige Paging-Parameter
- **WHEN** `page` kleiner als 1 oder keine Ganzzahl ist, oder `pageSize` kleiner als 1, größer als 50 oder keine Ganzzahl ist
- **THEN** antwortet der Endpunkt mit HTTP 400 und einem Validierungsfehler
