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
