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
