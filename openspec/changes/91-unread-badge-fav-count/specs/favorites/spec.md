## ADDED Requirements

### Requirement: REQ-FAV-02 Anzahl der Merkungen im Inserat
Die Detailansicht eines Inserats (`GET /api/listings/{id}`) SHALL angeben, wie viele Benutzer das Inserat gemerkt haben. Die Anzahl ist öffentlich und MUST auch ohne Anmeldung geliefert werden; Namen oder Ids dieser Benutzer MUST NOT enthalten sein.

#### Scenario: Gemerktes Inserat
- **GIVEN** Benutzer A und Benutzer B haben ein Inserat gemerkt
- **WHEN** ein nicht eingeloggter Besucher das Inserat abruft
- **THEN** enthält die Antwort die Anzahl 2 und keine Angaben zu A oder B

#### Scenario: Nicht gemerktes Inserat
- **GIVEN** niemand hat das Inserat gemerkt
- **WHEN** es abgerufen wird
- **THEN** enthält die Antwort die Anzahl 0

#### Scenario: Merken und Entfernen ändern die Anzahl
- **GIVEN** niemand hat das Inserat gemerkt
- **WHEN** ein Benutzer es merkt und das Inserat danach abgerufen wird
- **THEN** ist die Anzahl 1
- **AND** nachdem er es wieder entfernt hat, ist die Anzahl 0

#### Scenario: Merkungen anderer Inserate zählen nicht
- **GIVEN** ein Benutzer hat Inserat X gemerkt, aber nicht Inserat Y
- **WHEN** Inserat Y abgerufen wird
- **THEN** ist die Anzahl 0

### Requirement: REQ-FAV-02 Merk-Zähler auf der Detailseite
Die Inserat-Detailseite SHALL allen Besuchern anzeigen, wie viele Benutzer das Inserat gemerkt haben, z. B. „3 Personen haben das gemerkt“ bzw. „1 Person hat das gemerkt“. Bei 0 MUST kein Hinweis erscheinen. Merkt oder entfernt der Benutzer das Inserat auf der Seite selbst, MUST die Zahl sich ohne Neuladen anpassen.

#### Scenario: Mehrere Personen
- **GIVEN** 3 Benutzer haben das Inserat gemerkt
- **WHEN** ein Besucher die Detailseite öffnet
- **THEN** sieht er „3 Personen haben das gemerkt“

#### Scenario: Eine Person
- **GIVEN** 1 Benutzer hat das Inserat gemerkt
- **WHEN** ein Besucher die Detailseite öffnet
- **THEN** sieht er „1 Person hat das gemerkt“

#### Scenario: Niemand
- **GIVEN** niemand hat das Inserat gemerkt
- **WHEN** ein Besucher die Detailseite öffnet
- **THEN** sieht er keinen Hinweis zur Anzahl

#### Scenario: Eigenes Merken
- **GIVEN** ein eingeloggter Benutzer sieht ein Inserat, das 2 andere Benutzer gemerkt haben und er selbst nicht
- **WHEN** er auf den Merken-Button klickt
- **THEN** zeigt die Seite „3 Personen haben das gemerkt“

#### Scenario: Eigenes Entfernen
- **GIVEN** ein eingeloggter Benutzer hat das Inserat als einziger gemerkt und die Seite zeigt „1 Person hat das gemerkt“
- **WHEN** er den Merken-Button erneut klickt und das Entfernen gelingt
- **THEN** verschwindet der Hinweis
