## ADDED Requirements

### Requirement: REQ-INS-05 Bild zu einem Inserat hochladen

Der Besitzer SHALL Bilder zu seinem Inserat über `POST /api/listings/{id}/images` (multipart, Feld `file`) hochladen können. Die API MUST nur den Besitzer zulassen: bei einem fremden Inserat mit 403 als ProblemDetails antworten, ohne Login mit 401 und bei einem unbekannten Inserat mit 404 als ProblemDetails. Die API MUST nur JPG, PNG und WebP akzeptieren und das Format am tatsächlichen Dateiinhalt (Magic Bytes) prüfen, nicht an Endung oder Content-Type; SVG MUST abgelehnt werden. Pro Bild sind höchstens 5 MB und pro Inserat höchstens 5 Bilder erlaubt. Bei zu großem Inhalt, falschem Typ oder zu vielen Bildern MUST die API mit 400 als ProblemDetails antworten und nichts speichern. Die Datei MUST unter einem zufälligen Dateinamen gespeichert werden, nie unter dem Originalnamen oder einem Pfad aus Benutzereingaben. Die Response MUST das aktualisierte Inserat mit der festen Bild-URL in `imageUrls` enthalten, und die Datei MUST über diese URL abrufbar sein. Bestehende Inserate mit Bild-URLs MUST weiter funktionieren.

#### Scenario: Besitzer lädt ein Bild hoch

- **GIVEN** ein angemeldeter Benutzer besitzt ein Inserat
- **WHEN** er ein gültiges JPG-Bild hochlädt
- **THEN** antwortet die API mit 201 und das Inserat enthält die neue Bild-URL in `imageUrls`
- **AND** die Datei ist unter dieser URL abrufbar und trägt einen zufälligen Dateinamen

#### Scenario: Fremder Benutzer lädt ein Bild hoch

- **GIVEN** ein angemeldeter Benutzer besitzt das Inserat nicht
- **WHEN** er ein Bild hochlädt
- **THEN** antwortet die API mit 403 als ProblemDetails
- **AND** es wird keine Datei gespeichert und `imageUrls` bleibt unverändert

#### Scenario: Hochladen ohne Anmeldung

- **GIVEN** ein Benutzer ist nicht angemeldet
- **WHEN** er ein Bild hochladen will
- **THEN** antwortet die API mit 401
- **AND** es wird keine Datei gespeichert

#### Scenario: Unbekanntes Inserat beim Hochladen

- **GIVEN** ein angemeldeter Benutzer
- **WHEN** er ein Bild zu einem nicht existierenden Inserat hochlädt
- **THEN** antwortet die API mit 404 als ProblemDetails

#### Scenario: Erlaubte Bildformate

- **GIVEN** ein Besitzer lädt ein PNG- oder WebP-Bild mit passenden Magic Bytes hoch
- **WHEN** die Datei angenommen wird
- **THEN** antwortet die API mit 201
- **AND** die Datei ist unter der zurückgelieferten URL abrufbar

#### Scenario: Falscher Inhalt wird abgelehnt

- **GIVEN** ein Besitzer lädt eine Textdatei mit der Endung `.jpg` und Content-Type `image/jpeg` hoch
- **WHEN** die API den Inhalt prüft
- **THEN** antwortet die API mit 400 als ProblemDetails
- **AND** es wird keine Datei gespeichert und `imageUrls` bleibt unverändert

#### Scenario: SVG wird abgelehnt

- **GIVEN** ein Besitzer lädt ein SVG mit der Endung `.png` hoch
- **WHEN** die API den Inhalt prüft
- **THEN** antwortet die API mit 400 als ProblemDetails
- **AND** es wird keine Datei gespeichert

#### Scenario: Bild größer als 5 MB

- **GIVEN** ein Besitzer lädt ein Bild mit mehr als 5 MB hoch
- **WHEN** die API die Größe prüft
- **THEN** antwortet die API mit 400 als ProblemDetails
- **AND** es wird keine Datei gespeichert

#### Scenario: Höchstens fünf Bilder pro Inserat

- **GIVEN** ein Inserat hat bereits fünf Bilder
- **WHEN** der Besitzer ein weiteres Bild hochlädt
- **THEN** antwortet die API mit 400 als ProblemDetails
- **AND** es wird keine Datei gespeichert und `imageUrls` bleibt bei fünf Einträgen

#### Scenario: Bestehende Bild-URLs bleiben erhalten

- **GIVEN** ein Inserat hat eine bestehende externe Bild-URL
- **WHEN** der Besitzer ein Bild hochlädt
- **THEN** bleibt die externe URL in `imageUrls` erhalten
- **AND** die neue URL wird ergänzt

### Requirement: REQ-INS-05 Bild von einem Inserat entfernen

Der Besitzer SHALL ein hochgeladenes Bild über `DELETE /api/listings/{id}/images/{imageId}` entfernen können. Die API MUST nur den Besitzer zulassen: bei einem fremden Inserat mit 403 als ProblemDetails antworten, ohne Login mit 401 und bei einem unbekannten Inserat oder Bild mit 404 als ProblemDetails. Nach erfolgreichem Entfernen MUST die URL aus `imageUrls` verschwinden und die Datei gelöscht sein.

#### Scenario: Besitzer entfernt ein Bild

- **GIVEN** ein angemeldeter Benutzer besitzt ein Inserat mit einem hochgeladenen Bild
- **WHEN** er das Bild entfernt
- **THEN** antwortet die API mit 204
- **AND** die URL fehlt in `imageUrls` und die Datei ist nicht mehr abrufbar

#### Scenario: Fremder Benutzer entfernt ein Bild

- **GIVEN** ein angemeldeter Benutzer besitzt das Inserat nicht
- **WHEN** er ein Bild entfernen will
- **THEN** antwortet die API mit 403 als ProblemDetails
- **AND** die Bild-URL und die Datei bleiben erhalten

#### Scenario: Entfernen ohne Anmeldung

- **GIVEN** ein Benutzer ist nicht angemeldet
- **WHEN** er ein Bild entfernen will
- **THEN** antwortet die API mit 401
- **AND** die Bild-URL und die Datei bleiben erhalten

#### Scenario: Unbekanntes Bild oder Inserat

- **GIVEN** ein angemeldeter Benutzer
- **WHEN** er ein Bild mit unbekannter Bild-ID oder zu einem unbekannten Inserat entfernt
- **THEN** antwortet die API mit 404 als ProblemDetails

### Requirement: REQ-INS-05 Bilddateien beim Löschen des Inserats entfernen

Beim Löschen eines Inserats MUST die API die zugehörigen hochgeladenen Bilddateien mitlöschen. Fremde Bild-URLs werden dabei nicht angefasst. Wird das Löschen wegen vorhandener Konversationen abgelehnt, MUST die Dateien erhalten bleiben.

#### Scenario: Besitzer löscht Inserat mit hochgeladenen Bildern

- **GIVEN** ein angemeldeter Benutzer besitzt ein Inserat mit hochgeladenen Bildern
- **WHEN** er das Inserat löscht
- **THEN** antwortet die API mit 204
- **AND** die gespeicherten Bilddateien sind nicht mehr vorhanden und nicht mehr abrufbar

#### Scenario: Löschen mit Konversation lässt Dateien bestehen

- **GIVEN** ein Inserat mit hochgeladenem Bild hat eine Konversation
- **WHEN** der Besitzer das Inserat löschen will
- **THEN** antwortet die API mit 409
- **AND** die Bilddatei bleibt erhalten und abrufbar
