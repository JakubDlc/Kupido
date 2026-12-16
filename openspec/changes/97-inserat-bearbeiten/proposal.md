# Proposal

## Warum

Issue #97 setzt REQ-INS-05 (AP 4.2 „Bild-Upload“, Oberflächen-Teil) um. Die API aus #96 kann
bereits Bilder zu einem Inserat hochladen; im Formular unter `/listings/create` lassen sich
Bilder aber nur als URL eintragen. Benutzer sollen Bilder vom Gerät auswählen oder am Handy
direkt mit der Kamera aufnehmen können.

## Änderungen

- Das Formular „Inserat erstellen“ bekommt ein Dateifeld mit
  `accept="image/jpeg,image/png,image/webp"` und Mehrfachauswahl.
- Ausgewählte Bilder werden vor dem Speichern als Vorschau angezeigt und können einzeln
  entfernt werden; das erste Bild ist das Titelbild.
- Prüfung im Browser: höchstens 5 Bilder insgesamt, höchstens 5 MB pro Bild, nur JPG, PNG
  und WebP; Verstöße zeigen eine verständliche Meldung und verhindern den Upload.
- Beim Speichern wird zuerst das Inserat angelegt und danach jedes ausgewählte Bild über
  `POST /api/listings/{id}/images` hochgeladen. Der Speichern-Button bleibt währenddessen
  busy (`uiButton` mit `[busy]`, Fokus bleibt, siehe #81).
- Fehler der API (400/403) erscheinen als verständliche Meldung; das Formular behält alle
  Eingaben und kann erneut abgesendet werden, ohne ein zweites Inserat anzulegen.
- Die bestehenden Bild-URL-Felder bleiben erhalten (Entscheidung im Spec-Review), damit
  bestehende Tests und E2E-Flows aus #73/#77 unverändert grün bleiben. Die Gesamtzahl aus
  URLs und Dateien ist auf 5 begrenzt.
- Die Bearbeiten-Seite ist auf main noch ein Platzhalter (`listings/:id/edit`); der Upload
  gilt daher nur für das Erstellen.

Betroffene REQ-IDs: REQ-INS-05 (geändert, Oberfläche ergänzt).

## Capabilities

### New Capabilities

### Modified Capabilities

- `listings`: Bildauswahl, Vorschau, Prüfung und Upload im Formular (REQ-INS-05).

## Auswirkungen

- `frontend/src/app/features/listings/listing-create-page.ts` und `.html`: Dateiauswahl,
  Vorschau, Prüfung und Upload-Ablauf.
- `frontend/src/app/features/listings/listing.service.ts`: `uploadImage` über
  `POST /api/listings/{id}/images` (multipart, Feld `file`).
- `frontend/src/app/features/listings/listing-create-page.spec.ts`: Tests mit
  `REQ-INS-05`.
- `frontend/e2e/listing-create.spec.ts`: Upload eines Bildes im Browser-Test.
- Keine Backend-Änderung, keine Datenbankmigration, keine docker-compose-Änderung.

## Außerhalb des Scopes

- Nachträgliches Hochladen oder Entfernen von Bildern auf der Bearbeiten-Seite (Route ist
  Platzhalter, #69).
- Reihenfolge der Bilder ändern (im Issue als optional bezeichnet).
- Entfernen der Bild-URL-Eingabe (bleibt bestehen).
- Backend-Änderungen (#96 ist bereits gemerged).
