# search Specification

## Purpose
Definiert die Suche nach Inseraten über den Suchbegriff im Listings-Endpunkt. Das Paging ist in REQ-SRCH-07 beschrieben.

## Requirements

### Requirement: REQ-SRCH-01 Volltextsuche in Titel und Beschreibung
Der Endpunkt `GET /api/listings` MUST Inserate in Titel und Beschreibung ohne Beachtung der Groß-/Kleinschreibung suchen und die Treffer in `items` liefern. Die Standardreihenfolge ist `CreatedAt` absteigend, bei Gleichstand `Id` aufsteigend.

#### Scenario: Suchbegriff findet Titel und Beschreibung ohne Beachtung der Groß-/Kleinschreibung
- **WHEN** eine Anfrage einen Suchbegriff enthält, der im Titel oder in der Beschreibung eines Inserats vorkommt, auch mit abweichender Groß-/Kleinschreibung
- **THEN** enthält `items` das passende Inserat

#### Scenario: Neueste Inserate zuerst
- **WHEN** mehrere passende Inserate unterschiedliche Erstellungszeitpunkte haben
- **THEN** erscheinen die neuesten Inserate zuerst; bei gleichem Erstellungszeitpunkt entscheidet die aufsteigende `Id`

### Requirement: REQ-SRCH-02 Inserate nach Kategorie filtern
Der Endpunkt `GET /api/listings` MUST einen optionalen Kategorieparameter unterstützen und bei gesetztem Wert nur Inserate der exakt passenden Kategorie zurückgeben. Der Vergleich ignoriert Groß-/Kleinschreibung.

#### Scenario: Filtern nach Kategorie
- **WHEN** eine Anfrage eine Kategorie enthält
- **THEN** enthält `items` nur Inserate, deren Kategorie dem angegebenen Wert ohne Beachtung der Groß-/Kleinschreibung entspricht

#### Scenario: Kombination mit Textsuche
- **WHEN** eine Anfrage sowohl einen Suchbegriff als auch eine Kategorie enthält
- **THEN** enthält `items` nur Inserate, die den Suchbegriff in Titel oder Beschreibung und zugleich die angegebene Kategorie erfüllen

#### Scenario: Ohne Kategorie
- **WHEN** eine Anfrage keine nicht-leere Kategorie enthält
- **THEN** bleibt das bisherige Suchverhalten ohne Kategorieeinschränkung erhalten

#### Scenario: Paging mit Kategorie
- **WHEN** eine Anfrage eine Kategorie und Paging-Parameter enthält
- **THEN** werden Trefferzahl und Seiten aus den Ergebnissen nach Anwendung des Kategorie-Filters berechnet

### Requirement: REQ-SRCH-03 Inserate nach Preisspanne filtern
Der Endpunkt `GET /api/listings` MUST optionale Parameter `minPrice` und `maxPrice` unterstützen. Angegebene Grenzen sind inklusiv und müssen gemeinsam mit anderen Suchkriterien angewendet werden.

#### Scenario: Filtern mit minimalem und maximalem Preis
- **WHEN** eine Anfrage beide Preisgrenzen enthält
- **THEN** enthält `items` nur Inserate mit einem Preis größer oder gleich `minPrice` und kleiner oder gleich `maxPrice`

#### Scenario: Filtern mit nur einer Preisgrenze
- **WHEN** eine Anfrage nur `minPrice` oder nur `maxPrice` enthält
- **THEN** enthält `items` nur Inserate, die die angegebene inklusive Preisgrenze erfüllen

#### Scenario: Ohne Preisgrenzen
- **WHEN** eine Anfrage weder `minPrice` noch `maxPrice` enthält
- **THEN** bleibt das bisherige Suchverhalten ohne Preisfilter erhalten

#### Scenario: Preisfilter mit weiteren Kriterien und Paging
- **WHEN** eine Anfrage Preisgrenzen, weitere Suchkriterien und Paging-Parameter enthält
- **THEN** werden Trefferzahl und Seiten aus den Ergebnissen nach Anwendung aller Filter berechnet

### Requirement: REQ-SRCH-04 Inserate nach Ort filtern
Der Endpunkt `GET /api/listings` MUST einen optionalen Parameter `location` unterstützen. Der Ortsvergleich erfolgt ohne Beachtung der Groß-/Kleinschreibung und findet die Angabe innerhalb des gespeicherten Ortswerts.

#### Scenario: Filtern nach vollständigem oder teilweisem Ort
- **WHEN** eine Anfrage eine nicht-leere Ortsangabe enthält
- **THEN** enthält `items` nur Inserate, deren Ortswert die Angabe ohne Beachtung der Groß-/Kleinschreibung enthält

#### Scenario: Ohne Ortsangabe
- **WHEN** eine Anfrage keine nicht-leere Ortsangabe enthält
- **THEN** bleibt das bisherige Suchverhalten ohne Ortsfilter erhalten

#### Scenario: Ortsfilter mit weiteren Kriterien und Paging
- **WHEN** eine Anfrage Ort, weitere Suchkriterien und Paging-Parameter enthält
- **THEN** werden Trefferzahl und Seiten aus den Ergebnissen nach Anwendung aller Filter berechnet

### Requirement: REQ-SRCH-05 Inserate nach Zustand filtern
Der Endpunkt `GET /api/listings` MUST einen optionalen Parameter `condition` unterstützen und nur Inserate mit exakt passendem Zustand zurückgeben. Der Vergleich ignoriert Groß-/Kleinschreibung.

#### Scenario: Filtern nach Zustand
- **WHEN** eine Anfrage einen nicht-leeren Zustand enthält
- **THEN** enthält `items` nur Inserate mit exakt passendem Zustand ohne Beachtung der Groß-/Kleinschreibung

#### Scenario: Ohne Zustandsangabe
- **WHEN** eine Anfrage keine nicht-leere Zustandsangabe enthält
- **THEN** bleibt das bisherige Suchverhalten ohne Zustandsfilter erhalten

#### Scenario: Zustandsfilter mit weiteren Kriterien und Paging
- **WHEN** eine Anfrage Zustand, weitere Suchkriterien und Paging-Parameter enthält
- **THEN** werden Trefferzahl und Seiten aus den Ergebnissen nach Anwendung aller Filter berechnet

### Requirement: REQ-SRCH-06 Suchergebnisse sortieren
Der Endpunkt `GET /api/listings` MUST die Sortierung über den optionalen Parameter `sort` unterstützen. Zulässige Werte sind `newest`, `price_asc` und `price_desc`; fehlender Wert verwendet `newest`. Werte werden ohne Beachtung der Groß-/Kleinschreibung erkannt; unbekannte Werte führen zu HTTP 400.

#### Scenario: Neueste Inserate zuerst
- **WHEN** `sort` fehlt oder `newest` enthält
- **THEN** erscheinen Inserate nach Erstellungsdatum absteigend und bei Gleichstand nach ID aufsteigend

#### Scenario: Preis aufsteigend
- **WHEN** `sort=price_asc` angegeben ist
- **THEN** erscheinen Inserate nach Preis aufsteigend, bei gleichem Preis nach Erstellungsdatum absteigend und bei weiterem Gleichstand nach ID aufsteigend

#### Scenario: Preis absteigend
- **WHEN** `sort=price_desc` angegeben ist
- **THEN** erscheinen Inserate nach Preis absteigend, bei gleichem Preis nach Erstellungsdatum absteigend und bei weiterem Gleichstand nach ID aufsteigend

#### Scenario: Sortierung mit Filtern und Paging
- **WHEN** eine Anfrage Sortierung, Suchfilter und Paging-Parameter kombiniert
- **THEN** werden zuerst alle Suchfilter angewendet und anschließend die gefilterten Ergebnisse sortiert und paginiert

#### Scenario: Unbekannte Sortierung
- **WHEN** `sort` einen nicht unterstützten Wert enthält
- **THEN** antwortet der Endpunkt mit HTTP 400 und einem Validierungsfehler

### Requirement: REQ-SRCH-07 Suchergebnisse paginieren
`GET /api/listings` MUST über `page` und `pageSize` paginierte Ergebnisse mit `items`, `page`, `pageSize`, `totalCount` und `totalPages` liefern. Standardwerte sind `page=1` und `pageSize=20`; gültig sind `page >= 1` und `1 <= pageSize <= 50`.

#### Scenario: Standardwerte verwenden
- **WHEN** eine Anfrage weder `page` noch `pageSize` enthält
- **THEN** liefert die Antwort `page=1` und `pageSize=20`

#### Scenario: Angeforderte Seite liefern
- **WHEN** eine Anfrage gültige Werte für `page` und `pageSize` enthält
- **THEN** enthält `items` nur die Ergebnisse der angeforderten Seite und die Antwort weist die Gesamtzahl und Gesamtseiten aus

#### Scenario: Paging nach Anwendung kombinierter Filter
- **WHEN** eine Anfrage mehrere Suchfilter und Paging-Parameter kombiniert
- **THEN** werden `items`, `totalCount` und `totalPages` anhand der Ergebnisse nach Anwendung aller Filter berechnet

#### Scenario: Ungültige Paging-Werte
- **WHEN** `page` kleiner als 1 oder `pageSize` kleiner als 1 oder größer als 50 ist, oder ein Parameter keine Ganzzahl ist
- **THEN** antwortet der Endpunkt mit HTTP 400 und einem Validierungsfehler

### Requirement: REQ-SRCH-08 Suchfilter kombinieren
`GET /api/listings` MUST die angegebenen Filter `q`, `category`, `location`, `condition`, `minPrice` und `maxPrice` gemeinsam anwenden. Ein Inserat wird nur zurückgegeben, wenn es jedes gesetzte Kriterium erfüllt.

#### Scenario: Alle Suchfilter gemeinsam anwenden
- **WHEN** eine Anfrage Suchbegriff, Kategorie, Ort, Zustand und Preisgrenzen enthält
- **THEN** enthält `items` nur Inserate, die alle angegebenen Kriterien erfüllen

#### Scenario: Ein Kriterium passt nicht
- **WHEN** ein Inserat mindestens eines der gesetzten Suchkriterien nicht erfüllt
- **THEN** erscheint dieses Inserat nicht in `items`

#### Scenario: Trefferzahl und Paging nach kombinierten Filtern
- **WHEN** mehrere Filter zusammen mit Paging-Parametern angegeben werden
- **THEN** werden `totalCount`, `totalPages` und `items` aus den Ergebnissen nach Anwendung aller Filter berechnet

#### Scenario: Nicht gesetzte Filter
- **WHEN** eine Anfrage nur einen Teil der verfügbaren Filter enthält
- **THEN** werden nur die angegebenen Filter angewendet und die übrigen Suchkriterien bleiben unbeschränkt

### Requirement: REQ-SRCH-09 Startseite mit Liste und Filterleiste
Die Startseite MUST bestehende Inserate über die Such-API laden und mit einer Filterleiste, Sortierung und Pagination darstellen.

#### Scenario: Inserateliste initial laden
- **WHEN** die Startseite geöffnet wird
- **THEN** werden die ersten paginierten Inserate geladen und als Karten angezeigt

#### Scenario: Filterkombination anwenden
- **WHEN** Suchbegriff, Kategorie, Ort, Zustand oder Preisgrenzen gesetzt und angewendet werden
- **THEN** wird eine neue Anfrage mit allen aktiven Kriterien und Seite 1 gesendet

#### Scenario: Sortierung anwenden
- **WHEN** eine Sortieroption ausgewählt wird
- **THEN** wird die Ergebnisliste mit dem entsprechenden Sortierparameter neu geladen

#### Scenario: Seite wechseln
- **WHEN** der Nutzer die nächste oder vorherige Seite auswählt
- **THEN** wird die angeforderte Seite unter Beibehaltung der aktiven Filter geladen

#### Scenario: Kein Ergebnis anzeigen
- **WHEN** eine Suche keine Inserate findet
- **THEN** wird ein verständlicher Leerzustand angezeigt

#### Scenario: Fehler anzeigen
- **WHEN** das Laden der Inserate fehlschlägt
- **THEN** wird eine verständliche Fehlermeldung angezeigt

### Requirement: REQ-SRCH-10 Meldung bei leerem Ergebnis
Die Startseite MUST bei einer erfolgreichen Suche mit `items` ohne Einträge einen Leerzustand anzeigen.

#### Scenario: Keine Treffer gefunden
- **WHEN** die API eine erfolgreiche Antwort mit einer leeren Liste liefert
- **THEN** zeigt die Startseite eine Meldung wie `Keine Inserate gefunden` und einen Hinweis zum Ändern der Suche
