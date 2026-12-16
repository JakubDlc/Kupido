# favorites Specification

## Purpose
Eingeloggte Benutzer merken sich Inserate in einer persönlichen Merkliste, um sie später wiederzufinden.

## Requirements

### Requirement: REQ-FAV-01 Inserat merken
Ein eingeloggter Benutzer SHALL ein bestehendes Inserat zu seinen Favoriten hinzufügen können. Pro Benutzer und Inserat MUST es höchstens einen Favoriten geben; erneutes Hinzufügen ist erfolgreich und ändert nichts.

#### Scenario: Inserat hinzufügen
- **GIVEN** ein eingeloggter Benutzer und ein bestehendes Inserat, das nicht in seinen Favoriten ist
- **WHEN** er das Inserat zu den Favoriten hinzufügt
- **THEN** antwortet die API mit Erfolg
- **AND** das Inserat erscheint in seiner Favoritenliste

#### Scenario: Inserat doppelt hinzufügen
- **GIVEN** das Inserat ist bereits in den Favoriten des Benutzers
- **WHEN** er es erneut hinzufügt
- **THEN** antwortet die API mit Erfolg
- **AND** das Inserat erscheint genau einmal in seiner Favoritenliste

#### Scenario: Inserat existiert nicht
- **WHEN** ein eingeloggter Benutzer ein nicht existierendes Inserat hinzufügt
- **THEN** antwortet die API mit 404 als ProblemDetails

### Requirement: REQ-FAV-01 Favorit entfernen
Ein eingeloggter Benutzer SHALL ein Inserat aus seinen Favoriten entfernen können. Favoriten anderer Benutzer MUST davon unberührt bleiben.

#### Scenario: Favorit entfernen
- **GIVEN** das Inserat ist in den Favoriten des Benutzers
- **WHEN** er es entfernt
- **THEN** antwortet die API mit Erfolg
- **AND** das Inserat erscheint nicht mehr in seiner Favoritenliste

#### Scenario: Favoriten anderer bleiben erhalten
- **GIVEN** Benutzer A und Benutzer B haben dasselbe Inserat gemerkt
- **WHEN** A das Inserat entfernt
- **THEN** ist es weiterhin in der Favoritenliste von B

#### Scenario: Inserat zum Entfernen existiert nicht
- **WHEN** ein eingeloggter Benutzer ein nicht existierendes Inserat aus den Favoriten entfernt
- **THEN** antwortet die API mit 404 als ProblemDetails

### Requirement: REQ-FAV-01 Eigene Favoritenliste abrufen
Ein eingeloggter Benutzer SHALL seine Favoritenliste seitenweise (`page`, `pageSize`) abrufen können. Die Liste MUST ausschließlich seine eigenen Favoriten enthalten.

#### Scenario: Nur eigene Favoriten
- **GIVEN** Benutzer A hat Inserat X gemerkt und Benutzer B hat Inserat Y gemerkt
- **WHEN** A seine Favoritenliste abruft
- **THEN** enthält sie X und nicht Y

#### Scenario: Paging
- **GIVEN** ein Benutzer hat 3 Inserate gemerkt
- **WHEN** er `?page=2&pageSize=2` abruft
- **THEN** enthält die Antwort 1 Eintrag und die Gesamtanzahl 3

### Requirement: REQ-FAV-01 Nur für eingeloggte Benutzer
Alle Favoriten-Endpunkte MUST nicht eingeloggte Anfragen mit 401 ablehnen.

#### Scenario: Nicht eingeloggt
- **WHEN** eine nicht eingeloggte Anfrage einen Favoriten hinzufügt, entfernt oder die Liste abruft
- **THEN** antwortet die API mit 401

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

### Requirement: REQ-FAV-01 Seite Merkliste
Die Seite „Merkliste“ unter `/favorites` SHALL eingeloggten Benutzern ihre gemerkten Inserate seitenweise anzeigen und das Entfernen einzelner Inserate erlauben. Nicht eingeloggte Besucher MUST zur Anmeldung weitergeleitet werden.

#### Scenario: Merkliste anzeigen
- **GIVEN** ein eingeloggter Benutzer hat Inserate gemerkt
- **WHEN** er `/favorites` öffnet
- **THEN** sieht er seine gemerkten Inserate, jeweils mit Link zur Detailseite

#### Scenario: Inserat aus Merkliste entfernen
- **GIVEN** ein eingeloggter Benutzer ist auf der Merkliste
- **WHEN** er bei einem Inserat auf Entfernen klickt
- **THEN** verschwindet das Inserat aus der Liste

#### Scenario: Leere Merkliste
- **GIVEN** ein eingeloggter Benutzer hat nichts gemerkt
- **WHEN** er `/favorites` öffnet
- **THEN** sieht er einen Hinweis, dass die Merkliste leer ist

#### Scenario: Merkliste ohne Login
- **GIVEN** ein nicht eingeloggter Besucher
- **WHEN** er `/favorites` öffnet
- **THEN** wird er zur Anmeldung weitergeleitet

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
