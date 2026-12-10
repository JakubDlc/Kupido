# Spec Delta

## ADDED Requirements

### Requirement: REQ-INS-04 Detailseite eines Inserats

Das System SHALL ein einzelnes Inserat über `GET /api/listings/{id}` öffentlich, also ohne Anmeldung, bereitstellen. Die Antwort MUST die Bilder und die Daten des Inserats (Titel, Beschreibung, Preis, Kategorie, Ort, Zustand, Einstellungsdatum, Verkauft-Status) sowie den Namen des Verkäufers als `sellerName` enthalten. Ein unbekanntes Inserat MUST mit 404 als ProblemDetails beantwortet werden. Die Angular-Detailseite unter `/listings/:id` MUST diese Angaben anzeigen und ohne Login aufrufbar sein.

#### Scenario: Detailseite ohne Login aufrufbar

- **GIVEN** ein Besucher ist nicht angemeldet
- **WHEN** er `GET /api/listings/{id}` für ein existierendes Inserat aufruft
- **THEN** antwortet die API mit 200 und dem Inserat
- **AND** die Angular-Route `/listings/:id` verlangt keine Anmeldung

#### Scenario: Detailseite zeigt die Daten des Inserats

- **GIVEN** ein Inserat existiert
- **WHEN** ein Besucher die Detailseite öffnet
- **THEN** zeigt sie Titel, Beschreibung, Preis, Kategorie, Ort, Zustand und Einstellungsdatum des Inserats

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
