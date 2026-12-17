## MODIFIED Requirements

### Requirement: REQ-INS-02 Inserat bearbeiten

Der Besitzer SHALL sein eigenes Inserat über die API bearbeiten können. Beim Anlegen durch einen angemeldeten Benutzer MUST dieser als Besitzer gespeichert werden. Die Bearbeitung MUST nur dem Besitzer erlaubt sein; bei einem fremden Inserat MUST die API mit 403 als ProblemDetails antworten und das Inserat unverändert lassen. Ein unbekanntes Inserat MUST 404 liefern. Ungültige Angaben MUST mit 400 als ProblemDetails abgelehnt werden, ohne das Inserat zu ändern.
Die Angular-App SHALL unter `/listings/:id/edit` ein Formular für das eigene Inserat anbieten und die Route MUST nur für angemeldete Benutzer erreichbar sein. Die Seite MUST das Inserat über `GET /api/listings/{id}` laden, die Felder vorausfüllen und Änderungen über `ListingService.update` per `PUT /api/listings/{id}` speichern. Fremde Inserate MUST die Seite nicht bearbeiten und mit einer verständlichen Meldung ablehnen. Von „Meine Inserate“ MUST ein Link zum Bearbeiten erreichbar sein. Die Client-Regeln MUST den Grenzen der API entsprechen (Pflichtfelder, Preis 0,01–1.000.000, höchstens fünf Bild-URLs). API-Fehler (400/401/403/404) MUST die Seite als verständliche Meldung anzeigen, ohne Eingaben zu verlieren. Nach dem Speichern MUST die App die Detailseite öffnen und eine Erfolgsmeldung anzeigen. Während des Requests MUST ein erneutes Absenden verhindert werden.

#### Scenario: Besitzer bearbeitet sein Inserat

- **GIVEN** ein angemeldeter Benutzer besitzt ein Inserat
- **WHEN** er Titel, Beschreibung, Preis, Kategorie, Ort, Zustand und Bilder ändert
- **THEN** antwortet die API mit 200 und dem aktualisierten Inserat
- **AND** die Datenbank enthält die neuen Angaben

#### Scenario: Fremdes Inserat bearbeiten

- **GIVEN** ein angemeldeter Benutzer besitzt das Inserat nicht
- **WHEN** er es bearbeitet
- **THEN** antwortet die API mit 403 als ProblemDetails
- **AND** das Inserat bleibt unverändert

#### Scenario: Bearbeiten ohne Anmeldung

- **GIVEN** ein Benutzer ist nicht angemeldet
- **WHEN** er ein Inserat bearbeiten will
- **THEN** antwortet die API mit 401 und ändert nichts

#### Scenario: Unbekanntes Inserat bearbeiten

- **GIVEN** ein angemeldeter Benutzer
- **WHEN** er ein nicht existierendes Inserat bearbeitet
- **THEN** antwortet die API mit 404 als ProblemDetails

#### Scenario: Ungültige Angaben beim Bearbeiten

- **GIVEN** ein Besitzer lässt ein Pflichtfeld weg oder gibt mehr als fünf Bilder an
- **WHEN** er sein Inserat bearbeitet
- **THEN** antwortet die API mit 400 als ProblemDetails
- **AND** das Inserat bleibt unverändert

#### Scenario: Besitzer wird beim Anlegen gespeichert

- **GIVEN** ein angemeldeter Benutzer legt ein Inserat an
- **WHEN** das Inserat gespeichert wird
- **THEN** ist dieser Benutzer als Besitzer des Inserats eingetragen

#### Scenario: Bearbeiten-Seite lädt das eigene Inserat

- **GIVEN** ein angemeldeter Besitzer öffnet `/listings/:id/edit`
- **WHEN** die Seite das Inserat lädt
- **THEN** zeigt das Formular die vorhandenen Angaben und Bild-URLs
- **AND** die Eingaben sind mit den Werten des Inserats vorausgefüllt

#### Scenario: Änderungen speichern

- **GIVEN** ein angemeldeter Besitzer hat das Formular geändert
- **WHEN** er das Formular absendet
- **THEN** ruft `ListingService.update` `PUT /api/listings/{id}` mit den geänderten Werten auf
- **AND** die App öffnet nach Erfolg die Detailseite `/listings/{id}`
- **AND** die Erfolgsmeldung „Inserat gespeichert.“ erscheint

#### Scenario: Einstieg über „Meine Inserate“

- **GIVEN** ein angemeldeter Benutzer öffnet „Meine Inserate“
- **WHEN** er ein eigenes Inserat bearbeiten will
- **THEN** enthält die Karte einen Link auf `/listings/{id}/edit`

#### Scenario: Fremdes Inserat auf der Bearbeiten-Seite

- **GIVEN** ein angemeldeter Benutzer öffnet `/listings/:id/edit` für ein fremdes Inserat
- **WHEN** die Seite das Inserat lädt
- **THEN** zeigt die Seite eine verständliche Meldung statt des Formulars
- **AND** es wird kein `PUT /api/listings/{id}` gesendet

#### Scenario: Client-Regeln und Fehler auf der Bearbeiten-Seite

- **GIVEN** ein angemeldeter Besitzer ist auf `/listings/:id/edit`
- **WHEN** eine Eingabe ungültig ist oder die API mit 400/401/403/404 antwortet
- **THEN** zeigt die Seite eine verständliche Meldung am Feld bzw. am Formular
- **AND** die Eingaben bleiben erhalten und die Seite wird nicht verlassen
- **AND** während des Requests kann das Formular nicht erneut abgesendet werden
