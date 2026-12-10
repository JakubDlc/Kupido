# Proposal

## Why

Issue #25 (AP 6.1c). Die Nachrichten-API aus AP 6.1a (#21) und AP 6.1b (#23) ist für Benutzer erst nutzbar, wenn sie Verkäufer in der Oberfläche kontaktieren, ihren Posteingang sehen und Konversationen lesen und beantworten können (REQ-MSG-01, REQ-MSG-02).

## What Changes

- Kontaktformular auf der Inserat-Detailseite, mit dem ein eingeloggter Benutzer dem Verkäufer schreibt; Zeichenzähler bis 2000 Zeichen (Grenze der API).
- Seite „Nachrichten“ (Posteingang) unter `/messages`: eigene Konversationen nach letzter Nachricht sortiert, ungelesene hervorgehoben, „Mehr laden“ für weitere Seiten.
- Konversationsansicht unter `/messages/:id`: Nachrichten chronologisch, eigene und fremde unterscheidbar, Antwortfeld.
- Fehler der API werden als verständliche Meldung angezeigt (REQ-UI-02).

Betroffene REQ-IDs: REQ-MSG-01, REQ-MSG-02 (Oberfläche zu den Anforderungen aus #21 und #23).

## Capabilities

### New Capabilities

### Modified Capabilities
- `messaging`: Neue Anforderungen für die Oberfläche (Kontaktformular, Posteingang-Seite, Konversationsansicht). Die Capability ist seit #21/#23 auf `main`; die bestehenden API-Anforderungen bleiben unverändert.

## Impact

- Neuer Feature-Ordner `frontend/src/app/features/messages/` (Service, Kontaktformular, Posteingang, Konversation).
- Ersetzt die Platzhalter der Routen `messages` und `messages/:id` aus #3.
- **Eingriff in fremdes Feature (hiermit im Issue freigegeben):** Das Kontaktformular wird in die Inserat-Detailseite (#41) eingebunden; Review durch @WojciechMajch.
- Abhängigkeiten: #21, #23, #61 (Maximallänge 2000 Zeichen), Angular-Gerüst #3, REST-Client/Fehlerbehandlung #5, Design-System #4, Login-Zustand und `authGuard` aus #12, Inserat-Detailseite #41.

## Annahmen (bitte im Spec-Review bestätigen)

- Der Verkäufer sieht auf seinem eigenen Inserat kein Kontaktformular.
- Nicht eingeloggte Besucher sehen statt des Formulars einen Hinweis mit Link zur Anmeldung; `/messages` und `/messages/:id` sind nur mit Login erreichbar.
- Nach dem Senden über das Kontaktformular wird die Konversation geöffnet.

## Außerhalb des Scopes

- Backend (AP 6.1a, 6.1b).
- Ungelesen-Zähler im Header, Echtzeit-Aktualisierung, Löschen von Konversationen.
