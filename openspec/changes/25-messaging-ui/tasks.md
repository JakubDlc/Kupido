# Tasks

## 1. Service

- [ ] 1.1 Tests `it('REQ-MSG-01: ...')` und `it('REQ-MSG-02: ...')` für `MessagesService` (alle vier Aufrufe, HTTP gemockt) schreiben; Tests schlagen zunächst fehl
- [ ] 1.2 `MessagesService` umsetzen; Tests aus 1.1 sind grün

## 2. Kontaktformular (REQ-MSG-01)

- [ ] 2.1 Tests `it('REQ-MSG-01: ...')`: Senden und Navigation zur Konversation, leerer Text wird nicht gesendet, kein Formular für den Verkäufer, Hinweis mit Login-Link ohne Login, Fehlermeldung und Text bleibt bei API-Fehler; Tests schlagen zunächst fehl
- [ ] 2.2 `ContactSellerForm` umsetzen; Tests aus 2.1 sind grün
- [ ] 2.3 Formular in die Inserat-Detailseite einbinden (mit dem Inserate-Team abgestimmt); vorhandene Tests der Detailseite bleiben grün

## 3. Posteingang (REQ-MSG-02)

- [ ] 3.1 Tests `it('REQ-MSG-02: ...')`: Liste in API-Reihenfolge, ungelesene hervorgehoben, Leer-Hinweis, Guard leitet ohne Login zu `/login`; Tests schlagen zunächst fehl
- [ ] 3.2 `InboxPage` umsetzen, Platzhalter `messages` ersetzen, Guard setzen; Tests aus 3.1 sind grün

## 4. Konversationsansicht (REQ-MSG-01, REQ-MSG-02)

- [ ] 4.1 Tests `it('REQ-MSG-02: ...')` und `it('REQ-MSG-01: ...')`: chronologische Anzeige, eigene/fremde unterscheidbar, Antwort erscheint am Ende, Fehlermeldung bei 403/404; Tests schlagen zunächst fehl
- [ ] 4.2 `ConversationPage` umsetzen, Platzhalter `messages/:id` ersetzen, Guard setzen; Tests aus 4.1 sind grün

## 5. Abschluss

- [ ] 5.1 `docker compose up` startet; im Browser: Kontakt senden → Konversation, Verkäufer sieht Konversation als ungelesen, Öffnen entfernt Hervorhebung, Antwort funktioniert; `npm test -- --watch=false` und `dotnet test backend` sind grün
