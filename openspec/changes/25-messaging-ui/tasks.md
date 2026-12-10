# Tasks

## 1. Service

- [x] 1.1 Tests `it('REQ-MSG-01: ...')` und `it('REQ-MSG-02: ...')` für `MessagesService` (alle vier Aufrufe inkl. `notifyOnError: false` beim Senden, aktuelle User-Id aus dem Token; HTTP gemockt) schreiben; Tests schlagen zunächst fehl
- [x] 1.2 `MessagesService` und Modelle umsetzen; Tests aus 1.1 sind grün

## 2. Kontaktformular (REQ-MSG-01)

- [x] 2.1 Tests `it('REQ-MSG-01: ...')`: Senden und Navigation zur Konversation, leerer Text wird nicht gesendet, Zeichenzähler und Grenze 2000, kein Formular für den Verkäufer, Hinweis mit Login-Link ohne Login, Fehlermeldung und Text bleibt bei API-Fehler; Tests schlagen zunächst fehl
- [x] 2.2 `MessageComposer` und `ContactSellerForm` umsetzen; Tests aus 2.1 sind grün
- [x] 2.3 Formular in die Inserat-Detailseite (#41) einbinden, Review durch @WojciechMajch; vorhandene Tests der Detailseite bleiben grün, neuer Test: Formular erscheint auf der Detailseite

## 3. Posteingang (REQ-MSG-02)

- [ ] 3.1 Tests `it('REQ-MSG-02: ...')`: Liste in API-Reihenfolge mit Titel, Gegenüber (Ersatztext ohne Namen), Vorschau, Zeitpunkt; ungelesene hervorgehoben; „Mehr laden“ hängt an; Leer-Hinweis; Fehlermeldung; Guard leitet ohne Login zu `/login`; Tests schlagen zunächst fehl
- [ ] 3.2 `InboxPage` umsetzen, Platzhalter `messages` ersetzen, Guard setzen; Tests aus 3.1 sind grün

## 4. Konversationsansicht (REQ-MSG-01, REQ-MSG-02)

- [ ] 4.1 Tests `it('REQ-MSG-02: ...')` und `it('REQ-MSG-01: ...')`: chronologische Anzeige, eigene/fremde unterscheidbar, Antwort erscheint am Ende, Fehler beim Antworten behält Text, Fehlermeldung bei 403/404, Guard; Tests schlagen zunächst fehl
- [ ] 4.2 `ConversationPage` umsetzen, Platzhalter `messages/:id` ersetzen, Guard setzen; Tests aus 4.1 sind grün

## 5. Abschluss

- [ ] 5.1 `docker compose up` startet; im Browser: Kontakt senden → Konversation, Verkäufer sieht Konversation als ungelesen, Öffnen entfernt Hervorhebung, Antwort funktioniert, Zähler bis 2000; `npm test -- --watch=false` und `dotnet test backend` sind grün

## Workflow follow-up

- Change im selben PR archivieren, PR mit `Closes #25`, Review durch @WojciechMajch und @Nail-bsc.
