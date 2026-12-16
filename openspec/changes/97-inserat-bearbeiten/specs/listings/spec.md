## ADDED Requirements

### Requirement: REQ-INS-05 Bilder im Formular auswählen und hochladen

Das Formular unter `/listings/create` SHALL ein Dateifeld mit
`accept="image/jpeg,image/png,image/webp"` und Mehrfachauswahl anbieten. Ausgewählte Bilder
MUST es vor dem Speichern als Vorschau anzeigen; einzelne Bilder MUSS der Benutzer entfernen
können, und das erste Bild ist das Titelbild. Schon im Browser MUSS die App höchstens 5
Bilder insgesamt (Bild-URLs und Dateien zusammen), höchstens 5 MB pro Bild und nur JPG, PNG
bzw. WebP prüfen; bei einem Verstoß MUST eine verständliche Meldung erscheinen und die
Datei nicht übernommen oder hochgeladen werden. Beim Absenden MUST die App das Inserat über
`POST /api/listings` anlegen und danach die ausgewählten Bilder über den `ListingService`
per `POST /api/listings/{id}/images` hochladen und die Detailseite öffnen. Während des
Speicherns und Hochladens MUST der Submit-Button `busy` sein und den Fokus behalten.
Fehler der API (400/403) MUST die App als verständliche Meldung anzeigen, ohne dass das
Formular Eingaben verliert oder ein zweites Inserat angelegt wird.

#### Scenario: Auswahl zeigt Vorschau und Entfernen funktioniert

- **GIVEN** ein angemeldeter Benutzer ist auf `/listings/create`
- **WHEN** er zwei Bilder auswählt
- **THEN** zeigt das Formular für beide Bilder eine Vorschau
- **AND** nach dem Entfernen eines Bildes bleibt nur die Vorschau des anderen Bildes übrig

#### Scenario: Sechstes Bild wird abgelehnt

- **GIVEN** ein Benutzer hat bereits fünf Bilder ausgewählt oder als URL eingetragen
- **WHEN** er ein weiteres Bild auswählt
- **THEN** zeigt das Formular eine verständliche Meldung
- **AND** das sechste Bild wird nicht übernommen und nicht hochgeladen

#### Scenario: Zu große Datei wird abgelehnt

- **GIVEN** ein angemeldeter Benutzer ist auf `/listings/create`
- **WHEN** er eine Bilddatei mit mehr als 5 MB auswählt
- **THEN** zeigt das Formular eine verständliche Meldung
- **AND** die Datei wird nicht übernommen und nicht hochgeladen

#### Scenario: Falscher Dateityp wird abgelehnt

- **GIVEN** ein angemeldeter Benutzer ist auf `/listings/create`
- **WHEN** er eine Datei auswählt, die kein JPG, PNG oder WebP ist
- **THEN** zeigt das Formular eine verständliche Meldung
- **AND** die Datei wird nicht übernommen und nicht hochgeladen

#### Scenario: Erfolgreiches Speichern lädt die Bilder hoch

- **GIVEN** ein angemeldeter Benutzer hat das Formular ausgefüllt und mindestens ein Bild
  ausgewählt
- **WHEN** er das Formular absendet
- **THEN** legt die App das Inserat über `POST /api/listings` an
- **AND** lädt jedes Bild über `POST /api/listings/{id}/images` hoch
- **AND** öffnet die Detailseite, auf der die hochgeladenen Bilder erscheinen

#### Scenario: Busy-Zustand beim Hochladen

- **GIVEN** ein angemeldeter Benutzer hat das gültige Formular mit Bildern abgesendet
- **WHEN** das Anlegen oder Hochladen noch läuft
- **THEN** ist der Submit-Button busy und bleibt fokussierbar
- **AND** ein erneutes Absenden wird verhindert

#### Scenario: Serverfehler beim Hochladen behält die Eingaben

- **GIVEN** die API lehnt einen Bild-Upload mit 400 oder 403 ab
- **WHEN** der Benutzer das Formular mit Bildern absendet
- **THEN** zeigt das Formular eine verständliche Meldung
- **AND** alle Eingaben bleiben erhalten
- **AND** ein erneuter Versuch legt kein zweites Inserat an

#### Scenario: Bild-Upload im Browser

- **GIVEN** ein angemeldeter Benutzer öffnet `/listings/create` im Browser
- **WHEN** er das Formular ausfüllt, eine Bilddatei auswählt und absendet
- **THEN** wird die Datei hochgeladen und `GET /api/listings/{id}` enthält ihre Bild-URL
- **AND** die Detailseite zeigt das hochgeladene Bild
