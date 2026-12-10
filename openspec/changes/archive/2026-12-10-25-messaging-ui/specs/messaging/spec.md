## ADDED Requirements

### Requirement: REQ-MSG-01 Kontaktformular auf der Detailseite
Die Inserat-Detailseite SHALL eingeloggten Benutzern, die nicht Verkäufer des Inserats sind, ein Formular zeigen, mit dem sie dem Verkäufer eine Nachricht senden. Dem Verkäufer selbst MUST kein Formular angezeigt werden. Das Formular MUST die Zahl der eingegebenen Zeichen bis zur Grenze von 2000 Zeichen anzeigen.

#### Scenario: Nachricht senden
- **GIVEN** ein eingeloggter Benutzer ist auf der Detailseite eines fremden Inserats
- **WHEN** er eine Nachricht eingibt und absendet
- **THEN** wird die Nachricht gesendet und die zugehörige Konversation geöffnet

#### Scenario: Leere Nachricht
- **WHEN** der Benutzer das Formular ohne Text absenden will
- **THEN** wird nichts gesendet und das Formular weist auf den fehlenden Text hin

#### Scenario: Zeichenzähler und Grenze
- **WHEN** der Benutzer Text in das Formular eingibt
- **THEN** zeigt das Formular die Zahl der Zeichen von höchstens 2000 an
- **AND** mehr als 2000 Zeichen lassen sich nicht eingeben bzw. nicht senden

#### Scenario: Eigenes Inserat
- **WHEN** der Verkäufer die Detailseite seines eigenen Inserats öffnet
- **THEN** sieht er kein Kontaktformular

#### Scenario: Nicht eingeloggt
- **WHEN** ein nicht eingeloggter Besucher die Detailseite öffnet
- **THEN** sieht er statt des Formulars einen Hinweis mit Link zur Anmeldung

#### Scenario: Fehler beim Senden
- **WHEN** die API beim Senden einen Fehler meldet
- **THEN** zeigt die Oberfläche eine verständliche Fehlermeldung und der eingegebene Text bleibt erhalten

### Requirement: REQ-MSG-02 Posteingang-Seite
Die Seite `/messages` SHALL eingeloggten Benutzern ihre Konversationen sortiert nach der letzten Nachricht anzeigen, jeweils mit Inserat-Titel, Name des Gegenübers (ohne hinterlegten Namen ein neutraler Ersatztext), Vorschau der letzten Nachricht und Zeitpunkt. Konversationen mit ungelesenen Nachrichten MUST optisch hervorgehoben sein. Weitere Konversationen MUST seitenweise nachgeladen werden können.

#### Scenario: Posteingang anzeigen
- **GIVEN** ein eingeloggter Benutzer hat Konversationen
- **WHEN** er `/messages` öffnet
- **THEN** sieht er seine Konversationen in der Reihenfolge der API, ungelesene hervorgehoben

#### Scenario: Weitere Konversationen laden
- **GIVEN** ein eingeloggter Benutzer hat mehr Konversationen, als auf eine Seite passen
- **WHEN** er „Mehr laden“ wählt
- **THEN** werden die nächsten Konversationen unten an die Liste angehängt

#### Scenario: Gegenüber ohne Namen
- **GIVEN** das Gegenüber einer Konversation hat keinen Namen im Profil
- **WHEN** der Benutzer `/messages` öffnet
- **THEN** wird statt des Namens ein neutraler Ersatztext angezeigt

#### Scenario: Leerer Posteingang
- **GIVEN** ein eingeloggter Benutzer hat keine Konversationen
- **WHEN** er `/messages` öffnet
- **THEN** sieht er einen Hinweis, dass noch keine Nachrichten vorhanden sind

#### Scenario: Ohne Login
- **WHEN** ein nicht eingeloggter Besucher `/messages` oder `/messages/:id` öffnet
- **THEN** wird er zur Anmeldung weitergeleitet

### Requirement: REQ-MSG-02 Konversationsansicht
Die Seite `/messages/:id` SHALL die Nachrichten einer Konversation chronologisch anzeigen, eigene und fremde Nachrichten unterscheidbar darstellen und eine Antwort mit höchstens 2000 Zeichen ermöglichen (REQ-MSG-01). Fehler der API (z. B. 403, 404) MUST als verständliche Meldung erscheinen.

#### Scenario: Konversation öffnen
- **GIVEN** eine Konversation ist im Posteingang als ungelesen markiert
- **WHEN** der Benutzer sie öffnet und zurück zum Posteingang geht
- **THEN** sieht er die Nachrichten chronologisch und die Konversation ist im Posteingang nicht mehr hervorgehoben

#### Scenario: Antworten
- **GIVEN** der Benutzer ist in einer Konversation
- **WHEN** er eine Antwort absendet
- **THEN** erscheint die Antwort als eigene Nachricht am Ende der Konversation

#### Scenario: Fehler beim Antworten
- **WHEN** die API beim Senden der Antwort einen Fehler meldet
- **THEN** zeigt die Oberfläche eine verständliche Fehlermeldung und der eingegebene Text bleibt erhalten

#### Scenario: Fremde oder unbekannte Konversation
- **WHEN** der Benutzer eine Konversation öffnet, an der er nicht beteiligt ist oder die nicht existiert
- **THEN** sieht er eine verständliche Fehlermeldung statt der Nachrichten
