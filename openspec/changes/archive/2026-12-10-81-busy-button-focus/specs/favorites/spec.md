## MODIFIED Requirements

### Requirement: REQ-FAV-01 Merken-Button
Die Inserat-Detailseite und jede Inserat-Karte der Startseite SHALL einen Merken-Button zeigen, der für eingeloggte Benutzer anzeigt, ob das Inserat gemerkt ist, und beim Klick zwischen gemerkt und nicht gemerkt umschaltet. Auf der Karte MUST der Titel als Link zur Detailseite dienen; der Merken-Button MUST außerhalb dieses Links liegen.

#### Scenario: Inserat merken
- **GIVEN** ein eingeloggter Benutzer sieht ein nicht gemerktes Inserat
- **WHEN** er auf den Merken-Button klickt
- **THEN** wird das Inserat gemerkt und der Button zeigt den Zustand „gemerkt“

#### Scenario: Merken rückgängig machen
- **GIVEN** ein eingeloggter Benutzer sieht ein gemerktes Inserat
- **WHEN** er auf den Merken-Button klickt
- **THEN** wird das Inserat entfernt und der Button zeigt den Zustand „nicht gemerkt“

#### Scenario: Nicht eingeloggt
- **GIVEN** ein nicht eingeloggter Besucher
- **WHEN** er auf den Merken-Button klickt
- **THEN** wird er zur Anmeldung weitergeleitet

#### Scenario: Fehler beim Merken
- **WHEN** die API beim Merken oder Entfernen einen Fehler meldet
- **THEN** zeigt die Oberfläche eine verständliche Fehlermeldung und der Button behält seinen vorherigen Zustand

#### Scenario: Merken auf der Karte öffnet nicht die Detailseite
- **GIVEN** ein eingeloggter Benutzer sieht die Startseite mit Inserat-Karten
- **WHEN** er auf den Merken-Button einer Karte klickt
- **THEN** wird das Inserat gemerkt bzw. entfernt
- **AND** er bleibt auf der Startseite

#### Scenario: Titel der Karte öffnet die Detailseite
- **GIVEN** ein Besucher sieht die Startseite mit Inserat-Karten
- **WHEN** er auf den Titel einer Karte klickt
- **THEN** wird die Detailseite dieses Inserats geöffnet

#### Scenario: Tastaturbedienung der Karte
- **GIVEN** ein Besucher bedient die Startseite mit der Tastatur
- **WHEN** er mit Tab durch eine Inserat-Karte navigiert
- **THEN** erreicht er den Titel-Link und den Merken-Button jeweils einzeln

#### Scenario: Fokus bleibt nach dem Umschalten
- **GIVEN** ein eingeloggter Benutzer hat den Merken-Button per Tastatur fokussiert
- **WHEN** er ihn mit Leertaste oder Enter auslöst
- **THEN** bleibt der Fokus während und nach dem Umschalten auf dem Merken-Button

#### Scenario: Kein zweiter Aufruf während des Ladens
- **GIVEN** ein eingeloggter Benutzer hat auf den Merken-Button geklickt und die Antwort der API steht noch aus
- **WHEN** er erneut auf den Merken-Button klickt
- **THEN** wird kein zweiter Aufruf an die API gesendet
