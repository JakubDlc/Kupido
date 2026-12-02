## Purpose

Eingeloggte Benutzer merken sich Inserate in einer persönlichen Merkliste, um sie später wiederzufinden.

## ADDED Requirements

### Requirement: REQ-FAV-01 Merken-Button
Die Inserat-Karte und die Inserat-Detailseite SHALL einen Merken-Button zeigen, der für eingeloggte Benutzer anzeigt, ob das Inserat gemerkt ist, und beim Klick zwischen gemerkt und nicht gemerkt umschaltet.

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
