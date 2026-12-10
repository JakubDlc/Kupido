# Spec Delta

## Purpose

Benutzer legen Inserate nicht nur über die API, sondern auch über ein Formular in der Angular-App an.

## ADDED Requirements

### Requirement: REQ-INS-01 Inserat über ein Formular erstellen

Die Angular-App SHALL unter `/listings/create` ein Formular anbieten, das Titel, Beschreibung, Preis, Kategorie, Ort und Zustand als Pflichtfelder sowie optional bis zu fünf Bild-URLs erfasst. Die Route MUST nur für angemeldete Benutzer erreichbar sein. Das Absenden MUST `POST /api/listings` über den `ListingService` aufrufen. Die Client-Regeln MUST den Grenzen der API entsprechen (Titel ≤ 100, Beschreibung ≤ 4000, Preis 0,01–1.000.000, Kategorie ≤ 50, Ort ≤ 100, Zustand ≤ 50, höchstens fünf Bilder). Während des Requests MUST ein erneutes Absenden verhindert werden.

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
