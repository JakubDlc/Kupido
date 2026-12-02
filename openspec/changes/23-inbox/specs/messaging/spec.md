## Purpose

Käufer und Verkäufer stimmen sich über Nachrichten zu einem Inserat direkt ab, ohne Kontaktdaten außerhalb von Kupido austauschen zu müssen.

## ADDED Requirements

### Requirement: REQ-MSG-02 Posteingang abrufen
Ein eingeloggter Benutzer SHALL seitenweise (`page`, `pageSize`) alle Konversationen abrufen können, an denen er als Käufer oder Verkäufer beteiligt ist. Die Liste MUST nach dem Zeitpunkt der letzten Nachricht absteigend sortiert sein und keine fremden Konversationen enthalten.

#### Scenario: Eigene Konversationen als Käufer und Verkäufer
- **GIVEN** Benutzer A hat als Käufer eine Konversation und erhält als Verkäufer eine weitere
- **WHEN** A den Posteingang abruft
- **THEN** enthält er beide Konversationen

#### Scenario: Fremde Konversationen nicht sichtbar
- **GIVEN** Benutzer B und C haben eine Konversation, an der A nicht beteiligt ist
- **WHEN** A den Posteingang abruft
- **THEN** ist diese Konversation nicht enthalten

#### Scenario: Sortierung nach letzter Nachricht
- **GIVEN** A ist an Konversation X und Y beteiligt und die letzte Nachricht in X ist neuer als die in Y
- **WHEN** A den Posteingang abruft
- **THEN** steht X vor Y

#### Scenario: Nicht eingeloggt
- **WHEN** eine nicht eingeloggte Anfrage den Posteingang abruft
- **THEN** antwortet die API mit 401

### Requirement: REQ-MSG-02 Ungelesene Konversationen markieren
Jede Konversation im Posteingang SHALL angeben, ob sie für den abrufenden Benutzer ungelesene Nachrichten enthält. Ungelesen sind nur Nachrichten des Gegenübers, die der Benutzer noch nicht geöffnet hat; eigene Nachrichten MUST nie als ungelesen zählen.

#### Scenario: Neue Nachricht vom Gegenüber
- **GIVEN** der Käufer hat dem Verkäufer geschrieben und der Verkäufer hat die Konversation noch nicht geöffnet
- **WHEN** der Verkäufer den Posteingang abruft
- **THEN** ist die Konversation als ungelesen markiert

#### Scenario: Eigene Nachricht
- **GIVEN** der Käufer hat dem Verkäufer geschrieben
- **WHEN** der Käufer den Posteingang abruft
- **THEN** ist die Konversation für ihn nicht als ungelesen markiert

### Requirement: REQ-MSG-02 Konversation öffnen
Ein Beteiligter SHALL eine Konversation mit allen Nachrichten in zeitlicher Reihenfolge öffnen können. Das Öffnen MUST die Nachrichten des Gegenübers für ihn als gelesen markieren. Nicht Beteiligte MUST mit 403 abgewiesen werden.

#### Scenario: Öffnen markiert als gelesen
- **GIVEN** eine Konversation ist für den Verkäufer als ungelesen markiert
- **WHEN** der Verkäufer sie öffnet
- **THEN** erhält er alle Nachrichten in zeitlicher Reihenfolge
- **AND** im Posteingang ist sie danach für ihn nicht mehr als ungelesen markiert

#### Scenario: Lesestatus des Gegenübers bleibt
- **GIVEN** der Verkäufer hat geantwortet und der Käufer hat die Antwort noch nicht geöffnet
- **WHEN** der Verkäufer die Konversation erneut öffnet
- **THEN** bleibt die Konversation für den Käufer als ungelesen markiert

#### Scenario: Unbeteiligter öffnet Konversation
- **WHEN** ein eingeloggter Benutzer, der nicht beteiligt ist, die Konversation öffnet
- **THEN** antwortet die API mit 403 als ProblemDetails und der Lesestatus ändert sich nicht

#### Scenario: Konversation existiert nicht
- **WHEN** ein eingeloggter Benutzer eine nicht existierende Konversation öffnet
- **THEN** antwortet die API mit 404 als ProblemDetails
