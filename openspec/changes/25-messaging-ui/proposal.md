# Proposal

## Why

Issue #25 (AP 6.1c). Die Nachrichten-API aus AP 6.1a (#21) und AP 6.1b (#23) ist für Benutzer erst nutzbar, wenn sie Verkäufer in der Oberfläche kontaktieren, ihren Posteingang sehen und Konversationen lesen und beantworten können (REQ-MSG-01, REQ-MSG-02).

## What Changes

- Kontaktformular auf der Inserat-Detailseite, mit dem ein eingeloggter Benutzer dem Verkäufer schreibt.
- Seite „Nachrichten“ (Posteingang) unter `/messages`: eigene Konversationen nach letzter Nachricht sortiert, ungelesene hervorgehoben.
- Konversationsansicht unter `/messages/:id`: Nachrichten chronologisch, eigene und fremde unterscheidbar, Antwortfeld.
- Fehler der API werden als verständliche Meldung angezeigt (REQ-UI-02).

Betroffene REQ-IDs: REQ-MSG-01, REQ-MSG-02 (Oberfläche zu den Anforderungen aus #21 und #23).

## Capabilities

### New Capabilities
- `messaging`: Ergänzt um die Oberfläche für Nachrichten. Die Capability wird in #21 eingeführt; wird #21 zuerst archiviert, ist diese Delta-Spec eine Ergänzung der bestehenden Capability.

### Modified Capabilities

## Impact

- Neuer Feature-Ordner `frontend/src/app/features/messages/` (Service, Kontaktformular, Posteingang, Konversation).
- Ersetzt die Platzhalter der Routen `messages` und `messages/:id` aus #3.
- **Eingriff in fremdes Feature (hiermit im Issue freigegeben):** Das Kontaktformular wird in die Inserat-Detailseite des Inserate-Moduls eingebunden. Abstimmung mit dem Inserate-Team nötig.
- Abhängigkeiten: #21, #23, Angular-Gerüst #3, REST-Client/Fehlerbehandlung #5, Login-Zustand aus #12, Inserat-Detailseite des Inserate-Moduls.

## Annahmen (bitte im Spec-Review bestätigen)

- Der Verkäufer sieht auf seinem eigenen Inserat kein Kontaktformular.
- Nicht eingeloggte Besucher sehen statt des Formulars einen Hinweis mit Link zur Anmeldung; `/messages` und `/messages/:id` sind nur mit Login erreichbar.
- Nach dem Senden über das Kontaktformular wird die Konversation geöffnet.

## Außerhalb des Scopes

- Backend (AP 6.1a, 6.1b).
- Ungelesen-Zähler im Header, Echtzeit-Aktualisierung, Löschen von Konversationen.
