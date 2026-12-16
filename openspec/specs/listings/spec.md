# listings Specification

## Purpose
Benutzer stellen gebrauchte Artikel als Inserate ein. Diese Capability beschreibt das Anlegen eines Inserats mit Pflichtangaben, Bildern und dem Verkäufer, dem das Inserat gehört.

## Requirements

### Requirement: REQ-INS-01 Verkäufer am Inserat

Jedes Inserat SHALL genau einen Verkäufer haben: den Benutzer, der es angelegt hat. Die API MUST den Verkäufer aus der Anmeldung übernehmen und eine vom Client mitgeschickte Verkäufer-ID ignorieren. Die Antwort beim Anlegen MUST die ID des Verkäufers als `sellerId` enthalten.

#### Scenario: Verkäufer ist der eingeloggte Benutzer

- **GIVEN** ein Benutzer ist eingeloggt
- **WHEN** er ein gültiges Inserat anlegt
- **THEN** antwortet die API mit 201 und `sellerId` ist seine Benutzer-ID
- **AND** das gespeicherte Inserat hat ihn als Verkäufer

#### Scenario: Mitgeschickte fremde Verkäufer-ID wird ignoriert

- **GIVEN** ein Benutzer ist eingeloggt
- **WHEN** er ein gültiges Inserat mit der `sellerId` eines anderen Benutzers anlegt
- **THEN** antwortet die API mit 201 und `sellerId` ist seine eigene Benutzer-ID
- **AND** das gespeicherte Inserat hat ihn als Verkäufer, nicht den anderen Benutzer

### Requirement: REQ-INS-01 Anlegen nur mit Anmeldung

Nur eingeloggte Benutzer SHALL Inserate anlegen können. Ohne Anmeldung MUST die API mit 401 antworten und nichts speichern.

#### Scenario: Nicht eingeloggt

- **GIVEN** ein Client ohne Anmeldung
- **WHEN** er ein gültiges Inserat anlegt
- **THEN** antwortet die API mit 401
- **AND** es wird kein Inserat gespeichert

### Requirement: REQ-INS-02 Inserat bearbeiten

Der Besitzer SHALL sein eigenes Inserat über die API bearbeiten können. Beim Anlegen durch einen angemeldeten Benutzer MUST dieser als Besitzer gespeichert werden. Die Bearbeitung MUST nur dem Besitzer erlaubt sein; bei einem fremden Inserat MUST die API mit 403 als ProblemDetails antworten und das Inserat unverändert lassen. Ein unbekanntes Inserat MUST 404 liefern. Ungültige Angaben MUST mit 400 als ProblemDetails abgelehnt werden, ohne das Inserat zu ändern.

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

### Requirement: REQ-INS-01 Inserat erstellen

Ein Benutzer SHALL ein Inserat mit Titel, Beschreibung, Preis, Kategorie, Ort und Zustand anlegen können. Alle sechs Angaben MUST vorhanden und nicht leer sein; fehlt eine davon oder ist sie leer, MUST die API mit 400 als ProblemDetails antworten und nichts speichern. Ein gültiges Inserat MUST gespeichert und mit 201 samt ID zurückgegeben werden.

#### Scenario: Inserat mit allen Pflichtfeldern anlegen

- **GIVEN** ein Benutzer gibt Titel, Beschreibung, Preis, Kategorie, Ort und Zustand an
- **WHEN** er das Inserat anlegt
- **THEN** antwortet die API mit 201 und dem gespeicherten Inserat samt ID
- **AND** das Inserat liegt mit diesen Angaben in der Datenbank

#### Scenario: Pflichtfeld fehlt

- **GIVEN** ein Benutzer lässt Titel, Beschreibung, Preis, Kategorie, Ort oder Zustand weg
- **WHEN** er das Inserat anlegt
- **THEN** antwortet die API mit 400 als ProblemDetails
- **AND** es wird kein Inserat gespeichert

#### Scenario: Pflichtfeld ist leer

- **GIVEN** ein Benutzer gibt als Titel nur Leerzeichen an
- **WHEN** er das Inserat anlegt
- **THEN** antwortet die API mit 400 als ProblemDetails und speichert nichts

#### Scenario: Ungültiger Preis

- **GIVEN** ein Benutzer gibt einen Preis kleiner als 0,01 an
- **WHEN** er das Inserat anlegt
- **THEN** antwortet die API mit 400 als ProblemDetails und speichert nichts

### Requirement: REQ-INS-01 Bis zu fünf Bilder

Ein Inserat SHALL bis zu fünf Bilder annehmen können. Mehr als fünf Bilder MUST die API mit 400 als ProblemDetails ablehnen, ohne das Inserat zu speichern.

#### Scenario: Fünf Bilder anlegen

- **GIVEN** ein Benutzer gibt fünf Bilder an
- **WHEN** er das Inserat anlegt
- **THEN** antwortet die API mit 201 und das gespeicherte Inserat enthält alle fünf Bilder

#### Scenario: Sechs Bilder anlegen

- **GIVEN** ein Benutzer gibt sechs Bilder an
- **WHEN** er das Inserat anlegt
- **THEN** antwortet die API mit 400 als ProblemDetails und es wird kein Inserat gespeichert

### Requirement: REQ-INS-03 Inserat löschen

Der Besitzer SHALL sein eigenes Inserat über die API löschen können. Die API MUST nur dem Besitzer das Löschen erlauben; bei einem fremden Inserat MUST sie mit 403 als ProblemDetails antworten und das Inserat unverändert lassen. Ein unbekanntes Inserat MUST 404 liefern. Ohne Anmeldung MUST die API mit 401 antworten und nichts löschen. Gelöschte Inserate MUST über keine Abfrage auf die Inserate mehr auffindbar sein und dürfen daher in keiner Suche erscheinen.

#### Scenario: Besitzer löscht sein Inserat

- **GIVEN** ein angemeldeter Benutzer besitzt ein Inserat
- **WHEN** er es löscht
- **THEN** antwortet die API mit 204
- **AND** das Inserat ist nicht mehr gespeichert

#### Scenario: Gelöschtes Inserat erscheint nicht mehr in der Suche

- **GIVEN** ein Inserat wurde gelöscht
- **WHEN** nach Inseraten gesucht wird
- **THEN** enthält das Ergebnis das gelöschte Inserat nicht
- **AND** es existiert kein Datensatz des Inserats mehr, den eine Suche liefern könnte

#### Scenario: Fremdes Inserat löschen

- **GIVEN** ein angemeldeter Benutzer besitzt das Inserat nicht
- **WHEN** er es löscht
- **THEN** antwortet die API mit 403 als ProblemDetails
- **AND** das Inserat bleibt gespeichert

#### Scenario: Löschen ohne Anmeldung

- **GIVEN** ein Benutzer ist nicht angemeldet
- **WHEN** er ein Inserat löschen will
- **THEN** antwortet die API mit 401
- **AND** das Inserat bleibt gespeichert

#### Scenario: Unbekanntes Inserat löschen

- **GIVEN** ein angemeldeter Benutzer
- **WHEN** er ein nicht existierendes Inserat löscht
- **THEN** antwortet die API mit 404 als ProblemDetails

### Requirement: REQ-INS-03 Inserat als verkauft markieren

Der Besitzer SHALL sein eigenes Inserat als verkauft markieren können. Die Antwort MUST das Inserat mit `isSold: true` enthalten, und der Zustand MUST gespeichert sein. Die Markierung MUST nur dem Besitzer erlaubt sein; bei einem fremden Inserat MUST die API mit 403 als ProblemDetails antworten und das Inserat unverändert lassen. Ein unbekanntes Inserat MUST 404 liefern. Ohne Anmeldung MUST die API mit 401 antworten und nichts ändern.

#### Scenario: Besitzer markiert sein Inserat als verkauft

- **GIVEN** ein angemeldeter Benutzer besitzt ein Inserat
- **WHEN** er es als verkauft markiert
- **THEN** antwortet die API mit 200 und `isSold: true`
- **AND** die Datenbank enthält das Inserat als verkauft

#### Scenario: Fremdes Inserat als verkauft markieren

- **GIVEN** ein angemeldeter Benutzer besitzt das Inserat nicht
- **WHEN** er es als verkauft markiert
- **THEN** antwortet die API mit 403 als ProblemDetails
- **AND** das Inserat bleibt unverkauft

#### Scenario: Verkaufen ohne Anmeldung

- **GIVEN** ein Benutzer ist nicht angemeldet
- **WHEN** er ein Inserat als verkauft markieren will
- **THEN** antwortet die API mit 401 und ändert nichts

#### Scenario: Unbekanntes Inserat als verkauft markieren

- **GIVEN** ein angemeldeter Benutzer
- **WHEN** er ein nicht existierendes Inserat als verkauft markiert
- **THEN** antwortet die API mit 404 als ProblemDetails

#### Scenario: Erneutes Markieren als verkauft

- **GIVEN** ein Inserat ist bereits als verkauft markiert
- **WHEN** der Besitzer es erneut als verkauft markiert
- **THEN** antwortet die API mit 200 und `isSold: true`

### Requirement: REQ-INS-03 Inserat mit Konversationen nicht löschen

Existiert zu einem Inserat mindestens eine Konversation, MUST die API das Löschen ablehnen und mit 409 Conflict als `ProblemDetails` antworten. Die Antwort MUST den Grund nennen und einen Ausweg anbieten. Inserat, Konversationen und Nachrichten MUST dabei unverändert erhalten bleiben. Ein Inserat ohne Konversation MUST weiterhin gelöscht werden.

#### Scenario: Besitzer löscht Inserat mit Konversation

- **GIVEN** ein angemeldeter Benutzer besitzt ein Inserat, zu dem ein Käufer bereits eine Nachricht geschickt hat
- **WHEN** der Besitzer das Inserat löscht
- **THEN** antwortet die API mit 409 als ProblemDetails
- **AND** die Antwort nennt die Konversation als Grund
- **AND** das Inserat, die Konversation und die Nachricht sind weiterhin gespeichert

#### Scenario: Inserat ohne Konversation wird weiterhin gelöscht

- **GIVEN** ein angemeldeter Benutzer besitzt ein Inserat ohne Konversationen
- **WHEN** er es löscht
- **THEN** antwortet die API mit 204
- **AND** das Inserat ist nicht mehr gespeichert

### Requirement: REQ-INS-04 Detailseite eines Inserats

Das System SHALL ein einzelnes Inserat über `GET /api/listings/{id}` ohne Anmeldung bereitstellen. Die Antwort MUST die Daten und Bilder des Inserats sowie den Namen des Verkäufers als `sellerName` enthalten. Ein unbekanntes Inserat MUST mit 404 als ProblemDetails beantwortet werden. Die Angular-Detailseite unter `/listings/:id` MUST diese Angaben ohne Login anzeigen.

#### Scenario: Detailseite ohne Login aufrufbar

- **GIVEN** ein Besucher ist nicht angemeldet
- **WHEN** er `GET /api/listings/{id}` für ein existierendes Inserat aufruft
- **THEN** antwortet die API mit 200 und dem Inserat
- **AND** die Angular-Route `/listings/:id` verlangt keine Anmeldung

#### Scenario: Detailseite zeigt die Daten des Inserats

- **GIVEN** ein Inserat existiert
- **WHEN** ein Besucher die Detailseite öffnet
- **THEN** zeigt sie Titel, Beschreibung, Preis, Kategorie, Ort, Zustand, Einstellungsdatum und Verkauft-Status des Inserats
- **AND** die Antwort von `GET /api/listings/{id}` enthält diese Daten

#### Scenario: Detailseite zeigt die Bilder des Inserats

- **GIVEN** ein Inserat hat mehrere Bild-URLs
- **WHEN** ein Besucher die Detailseite öffnet
- **THEN** zeigt sie alle Bilder des Inserats
- **AND** ohne Bilder zeigt sie einen verständlichen Platzhalter statt eines defekten Bildes

#### Scenario: Detailseite zeigt den Verkäufernamen

- **GIVEN** der Verkäufer eines Inserats hat in seinem Profil den Namen „Anna Muster“ gespeichert
- **WHEN** ein Besucher `GET /api/listings/{id}` aufruft
- **THEN** enthält die Antwort `sellerName` mit „Anna Muster“
- **AND** die Detailseite zeigt diesen Namen an

#### Scenario: Unbekanntes Inserat

- **GIVEN** ein Besucher
- **WHEN** er `GET /api/listings/{id}` für ein nicht existierendes Inserat aufruft
- **THEN** antwortet die API mit 404 als ProblemDetails
- **AND** die Detailseite zeigt eine verständliche Meldung statt eines leeren Inhalts

### Requirement: REQ-INS-01 Inserat über ein Formular erstellen

Die Angular-App SHALL unter `/listings/create` ein Formular anbieten, das Titel, Beschreibung, Preis, Kategorie, Ort und Zustand als Pflichtfelder sowie optional bis zu fünf Bild-URLs erfasst. Die Route MUST nur für angemeldete Benutzer erreichbar sein. Das Absenden MUST `POST /api/listings` über den `ListingService` aufrufen. Die Client-Regeln MUST den Grenzen der API entsprechen. Während des Requests MUST ein erneutes Absenden verhindert werden.

#### Scenario: Gültiges Inserat anlegen

- **GIVEN** ein angemeldeter Benutzer ist auf `/listings/create`
- **WHEN** er alle Pflichtfelder ausfüllt und das Formular absendet
- **THEN** sendet die App die Werte an `POST /api/listings`
- **AND** nach 201 öffnet sie die Detailseite des neuen Inserats

#### Scenario: Pflichtfeld fehlt

- **GIVEN** ein angemeldeter Benutzer lässt ein Pflichtfeld leer
- **WHEN** er das Formular absendet
- **THEN** zeigt das Formular eine Meldung am betroffenen Feld
- **AND** es wird keine Anfrage an die API gesendet

#### Scenario: API lehnt die Eingaben ab

- **GIVEN** die API antwortet auf das Absenden mit 400
- **WHEN** die Antwort Feldangaben enthält
- **THEN** zeigt das Formular eine verständliche Meldung und markiert die betroffenen Felder
- **AND** der Benutzer bleibt auf dem Formular, ohne dass ein Inserat geöffnet wird

#### Scenario: Nur angemeldet erreichbar

- **GIVEN** ein Benutzer ist nicht angemeldet
- **WHEN** er `/listings/create` aufruft
- **THEN** leitet die App ihn auf `/login` mit `returnUrl` für das Formular um

#### Scenario: Client-Regeln entsprechen den API-Grenzen

- **GIVEN** ein angemeldeter Benutzer ist auf `/listings/create`
- **WHEN** eine Eingabe die Grenzen der API verletzt (Titel > 100, Beschreibung > 4000, Preis außerhalb 0,01–1.000.000, Kategorie > 50, Ort > 100, Zustand > 50 Zeichen oder mehr als fünf Bilder)
- **THEN** ist das Formular ungültig
- **AND** es wird keine Anfrage an die API gesendet

#### Scenario: Kein erneutes Absenden während des Requests

- **GIVEN** ein angemeldeter Benutzer hat das gültige Formular abgesendet
- **WHEN** der Request noch läuft
- **THEN** kann das Formular nicht erneut abgesendet werden

### Requirement: REQ-INS-01 Inserat im Browser anlegen

Der Ablauf „Inserat über das Formular anlegen“ SHALL durch einen Playwright-Test gegen die laufende API abgesichert werden. Der Test MUST sich als echter Benutzer anmelden, das Formular unter `/listings/create` ausfüllen, absenden und die Detailseite des angelegten Inserats prüfen.

#### Scenario: Gültiges Inserat anlegen

- **GIVEN** ein angemeldeter Benutzer öffnet das Formular unter `/listings/create`
- **WHEN** er alle Pflichtfelder und eine Bild-URL ausfüllt und das Formular absendet
- **THEN** wird er auf `/listings/{id}` weitergeleitet
- **AND** die Detailseite zeigt Titel, Preis, Ort, Zustand und Beschreibung
- **AND** die Erfolgsmeldung „Inserat erstellt.“ erscheint
- **AND** `GET /api/listings/{id}` liefert dasselbe Inserat mit Titel und Preis

#### Scenario: Fehlende Weiterleitung

- **GIVEN** nach dem Absenden wird nicht auf die Detailseite navigiert
- **WHEN** der Browser-Test den Ablauf ausführt
- **THEN** schlägt der Test fehl, weil die erwartete URL `/listings/{id}` nicht erreicht wird

#### Scenario: Browserfehler

- **GIVEN** der Ablauf läuft durch
- **WHEN** der Browser einen Konsolen- oder Seitenfehler meldet
- **THEN** schlägt der Test fehl
