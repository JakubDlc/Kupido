# messaging Specification

## Purpose
Käufer und Verkäufer stimmen sich über Nachrichten zu einem Inserat direkt ab, ohne Kontaktdaten außerhalb von Kupido austauschen zu müssen.

## Requirements

### Requirement: REQ-MSG-01 Verkäufer kontaktieren
Ein eingeloggter Benutzer SHALL dem Verkäufer eines Inserats eine Textnachricht schreiben können. Pro Inserat und Käufer MUST es genau eine Konversation geben; weitere Nachrichten desselben Käufers zum selben Inserat werden an diese Konversation angehängt.

#### Scenario: Erste Nachricht zu einem Inserat
- **GIVEN** ein eingeloggter Benutzer, der nicht Verkäufer des Inserats ist, hat zu diesem Inserat noch keine Konversation
- **WHEN** er dem Verkäufer eine Nachricht schreibt
- **THEN** antwortet die API mit 201 und der gespeicherten Nachricht
- **AND** es existiert eine Konversation zwischen ihm und dem Verkäufer zu diesem Inserat

#### Scenario: Weitere Nachricht zum selben Inserat
- **GIVEN** ein Käufer hat zu einem Inserat bereits eine Konversation
- **WHEN** er dem Verkäufer erneut über das Inserat schreibt
- **THEN** wird die Nachricht an die bestehende Konversation angehängt und es entsteht keine zweite Konversation

#### Scenario: Verschiedene Käufer
- **GIVEN** Käufer A hat dem Verkäufer zu einem Inserat geschrieben
- **WHEN** Käufer B demselben Verkäufer zum selben Inserat schreibt
- **THEN** entsteht für B eine eigene Konversation, getrennt von der von A

#### Scenario: Inserat existiert nicht
- **WHEN** ein eingeloggter Benutzer zu einem nicht existierenden Inserat schreibt
- **THEN** antwortet die API mit 404 als ProblemDetails

### Requirement: REQ-MSG-01 Nicht sich selbst schreiben
Ein Benutzer MUST NOT eine Konversation zu seinem eigenen Inserat beginnen.

#### Scenario: Verkäufer schreibt an eigenes Inserat
- **WHEN** der Verkäufer eines Inserats über dieses Inserat eine Nachricht schreibt
- **THEN** antwortet die API mit 400 als ProblemDetails und es entsteht keine Konversation

### Requirement: REQ-MSG-01 In bestehender Konversation antworten
Beide Beteiligten einer Konversation (Käufer und Verkäufer) SHALL weitere Nachrichten in dieser Konversation schreiben können. Andere Benutzer MUST abgewiesen werden.

#### Scenario: Verkäufer antwortet
- **GIVEN** ein Käufer hat dem Verkäufer geschrieben
- **WHEN** der Verkäufer in dieser Konversation antwortet
- **THEN** antwortet die API mit 201 und die Nachricht gehört zu dieser Konversation

#### Scenario: Unbeteiligter schreibt in fremde Konversation
- **WHEN** ein eingeloggter Benutzer, der weder Käufer noch Verkäufer der Konversation ist, darin schreibt
- **THEN** antwortet die API mit 403 als ProblemDetails

#### Scenario: Konversation existiert nicht
- **WHEN** ein eingeloggter Benutzer in eine nicht existierende Konversation schreibt
- **THEN** antwortet die API mit 404 als ProblemDetails

### Requirement: REQ-MSG-01 Gültige Nachricht und Login
Eine Nachricht MUST nicht leer sein, nicht nur aus Leerzeichen bestehen und höchstens 2000 Zeichen lang sein. Alle Endpunkte zum Senden MUST nicht eingeloggte Anfragen ablehnen.

#### Scenario: Leere Nachricht
- **WHEN** ein eingeloggter Benutzer eine leere Nachricht oder nur Leerzeichen sendet
- **THEN** antwortet die API mit 400 als ProblemDetails und speichert nichts

#### Scenario: Zu lange Nachricht
- **WHEN** ein eingeloggter Benutzer eine Nachricht mit mehr als 2000 Zeichen sendet
- **THEN** antwortet die API mit 400 als ProblemDetails und speichert nichts

#### Scenario: Nicht eingeloggt
- **WHEN** eine nicht eingeloggte Anfrage eine Nachricht sendet
- **THEN** antwortet die API mit 401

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
