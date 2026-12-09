## MODIFIED Requirements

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
