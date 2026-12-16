## ADDED Requirements

### Requirement: REQ-MSG-03 Anzahl ungelesener Konversationen abrufen
Ein eingeloggter Benutzer SHALL die Anzahl seiner Konversationen mit ungelesenen Nachrichten abrufen können, ohne den Posteingang zu laden. Gezählt wird jede Konversation einmal, in der es für ihn ungelesene Nachrichten im Sinne von REQ-MSG-02 gibt. Nicht eingeloggte Anfragen MUST mit 401 abgelehnt werden.

#### Scenario: Mehrere ungelesene Nachrichten in einer Konversation
- **GIVEN** der Verkäufer hat in Konversation X zwei und in Konversation Y eine ungelesene Nachricht
- **WHEN** er die Anzahl abruft
- **THEN** antwortet die API mit 200 und der Anzahl 2

#### Scenario: Eigene Nachrichten und fremde Konversationen zählen nicht
- **GIVEN** Benutzer A hat nur selbst geschrieben und B und C haben eine Konversation mit ungelesenen Nachrichten, an der A nicht beteiligt ist
- **WHEN** A die Anzahl abruft
- **THEN** ist die Anzahl 0

#### Scenario: Öffnen senkt die Anzahl
- **GIVEN** der Verkäufer hat eine Konversation mit ungelesenen Nachrichten und die Anzahl ist 1
- **WHEN** er die Konversation öffnet und die Anzahl erneut abruft
- **THEN** ist die Anzahl 0

#### Scenario: Nicht eingeloggt
- **WHEN** eine nicht eingeloggte Anfrage die Anzahl abruft
- **THEN** antwortet die API mit 401

### Requirement: REQ-MSG-03 Ungelesen-Badge im Header
Der Menüpunkt „Nachrichten“ im Header SHALL eingeloggten Benutzern die Anzahl ihrer Konversationen mit ungelesenen Nachrichten als Badge zeigen: ab 1 sichtbar, ab 10 als „9+“. Die Anzahl MUST für Screenreader als Text verfügbar sein. Nach dem Öffnen einer Konversation MUST das Badge die neue Anzahl zeigen. Gäste MUST kein Badge sehen.

#### Scenario: Ungelesene Konversationen
- **GIVEN** ein eingeloggter Benutzer hat 3 Konversationen mit ungelesenen Nachrichten
- **WHEN** er eine Seite mit dem Header öffnet
- **THEN** zeigt der Menüpunkt „Nachrichten“ das Badge „3“

#### Scenario: Zehn oder mehr
- **GIVEN** ein eingeloggter Benutzer hat 10 oder mehr Konversationen mit ungelesenen Nachrichten
- **WHEN** er eine Seite mit dem Header öffnet
- **THEN** zeigt das Badge „9+“

#### Scenario: Nichts ungelesen
- **GIVEN** ein eingeloggter Benutzer hat keine ungelesenen Nachrichten
- **WHEN** er eine Seite mit dem Header öffnet
- **THEN** zeigt der Menüpunkt „Nachrichten“ kein Badge

#### Scenario: Aktualisierung nach dem Öffnen
- **GIVEN** das Badge zeigt „1“
- **WHEN** der Benutzer die ungelesene Konversation öffnet
- **THEN** verschwindet das Badge, ohne dass die Seite neu geladen wird

#### Scenario: Gast
- **WHEN** ein nicht eingeloggter Besucher eine Seite mit dem Header öffnet
- **THEN** zeigt der Header kein Badge und fragt die Anzahl nicht bei der API ab
