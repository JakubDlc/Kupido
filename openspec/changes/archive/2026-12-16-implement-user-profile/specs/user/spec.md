# Spec Delta

## Purpose

Die Capability ermöglicht angemeldeten Benutzern, ihr eigenes Profil zu pflegen und ihre eigenen Inserate in einer persönlichen Übersicht zu sehen.

## ADDED Requirements

### Requirement: REQ-USR-01 Eigenes Profil anzeigen und bearbeiten

Das System SHALL angemeldeten Benutzern ihr eigenes Profil über die aus dem gültigen JWT ermittelte Identität anzeigen und die Felder Name, Ort und Telefon bearbeiten lassen. Änderungen MUST persistiert werden und beim erneuten Abruf sichtbar sein. Ein Benutzer MUST kein fremdes Profil ändern können.

#### Scenario: Eigenes Profil anzeigen

- **GIVEN** ein Benutzer ist mit einem gültigen JWT angemeldet und sein Benutzerkonto enthält Profilwerte
- **WHEN** der Client `GET /api/users/me` aufruft
- **THEN** antwortet die API mit HTTP 200 und dem eigenen Profil einschließlich Name, Ort und Telefon

#### Scenario: Änderungen an Name, Ort und Telefon speichern

- **GIVEN** ein Benutzer ist angemeldet und sendet neue Werte für Name, Ort und Telefon an `PUT /api/users/me`
- **WHEN** die API die Anfrage erfolgreich verarbeitet
- **THEN** antwortet sie mit HTTP 200 und den gespeicherten Profilwerten
- **AND** ein anschließender `GET /api/users/me` liefert dieselben Werte

#### Scenario: Fremdes Profil kann nicht geändert werden

- **GIVEN** Benutzer A ist angemeldet und Benutzer B besitzt ein anderes Profil
- **WHEN** Benutzer A versucht, das Profil von B über einen Benutzerbezeichner oder eine fremde Ressource zu ändern
- **THEN** wird der Zugriff abgewiesen und das Profil von B bleibt unverändert
- **AND** die geplante API stellt keine Update-Route bereit, die eine fremde User-ID akzeptiert

#### Scenario: Profilzugriff ohne gültigen JWT

- **GIVEN** der Client besitzt keinen gültigen JWT
- **WHEN** er `GET /api/users/me` oder `PUT /api/users/me` aufruft
- **THEN** antwortet die API mit HTTP 401 als `ProblemDetails`-kompatibler Fehlerantwort

### Requirement: REQ-USR-02 Meine Inserate anzeigen

Das System SHALL angemeldeten Benutzern eine serverseitig nach der JWT-Identität gefilterte, paginierte Liste ihrer eigenen Inserate bereitstellen. Fremde Inserate MUST nicht in der Antwort enthalten sein. Die Angular-Ansicht MUST bei null eigenen Inseraten einen verständlichen Leerzustand anzeigen.

#### Scenario: Nur eigene Inserate anzeigen

- **GIVEN** Benutzer A besitzt ein Inserat und Benutzer B besitzt ein anderes Inserat
- **WHEN** A `GET /api/listings/mine?page=1&pageSize=20` aufruft
- **THEN** enthält die Antwort ausschließlich das Inserat von A
- **AND** das Inserat von B ist nicht enthalten

#### Scenario: Keine eigenen Inserate

- **GIVEN** ein angemeldeter Benutzer besitzt keine Inserate
- **WHEN** er die Angular-Ansicht „Meine Inserate“ öffnet
- **THEN** zeigt die Ansicht einen verständlichen Leerzustand an
- **AND** die Ansicht meldet keinen Fehler, nur weil die Liste leer ist

