# Design

## Betroffene API-Endpunkte

- `POST /api/listings` (unverändert, REQ-INS-01): legt das Inserat mit den optionalen
  Bild-URLs an.
- `POST /api/listings/{id}/images` (aus #96, REQ-INS-05): multipart mit Feld `file`; lädt
  ein Bild hoch und liefert das aktualisierte Inserat zurück.
- Kein neuer Endpunkt. `DELETE /api/listings/{id}/images/{imageId}` wird im
  Erstellen-Formular nicht benötigt.

## EF-Core-Entitäten / Migrationen

Keine. `Listing.ImageUrls` bleibt eine Liste von URLs; hochgeladene Bilder ergänzen die
Liste über die bestehende API.

## docker-compose

Keine Änderung. Der vom Backend ausgelieferte Pfad `/api/images/...` läuft über denselben
`/api/`-Proxy wie die übrige API.

## Frontend

- `ListingService.uploadImage(listingId, file)` erstellt `FormData` mit `file` und ruft
  `ApiClient.post` mit `notifyOnError: false` auf, damit das Formular die Meldung setzt.
- `ListingCreatePage` führt die ausgewählten Dateien in einem Signal
  (`{ file, previewUrl, uploaded }`). Vorschauen entstehen über `URL.createObjectURL` und
  werden beim Entfernen bzw. beim Verlassen der Komponente freigegeben (`revokeObjectURL`).
- Dateiprüfung im Browser vor dem Hinzufügen: MIME-Typ `image/jpeg`, `image/png` oder
  `image/webp`, Größe ≤ 5 MB, Gesamtzahl aus Bild-URLs und Dateien ≤ 5. Ungültige Dateien
  werden nicht übernommen, eine Meldung erscheint am Bilder-Abschnitt.
- Absenden: `POST /api/listings` mit den Formwerten; danach werden die noch nicht
  hochgeladenen Dateien nacheinander über `POST /api/listings/{id}/images` geschickt. Die
  angelegte ID wird gemerkt: Schlägt ein Upload fehl, bleiben alle Eingaben erhalten und ein
  erneuter Klick lädt nur die offenen Bilder hoch, statt ein weiteres Inserat anzulegen.
- Während des gesamten Ablaufs bleibt `saving` true; der Submit-Button ist `busy`
  (`aria-busy`, `aria-disabled`, kein natives `disabled` → Fokus bleibt, #81).
- Fehler beim Upload werden als verständliche Meldung angezeigt (400: Format/Größe/Anzahl,
  403: fremdes Inserat, sonst die Meldung des `ApiError`).

## Tests

- `listing-create-page.spec.ts` mit `it('REQ-INS-05: ...')` für Vorschau/Entfernen,
  Client-Prüfung (6. Bild, > 5 MB, falscher Typ), erfolgreichen Upload mit Navigation zur
  Detailseite, Busy-Zustand/Fokus und Serverfehler (400/403) mit erhaltenen Eingaben.
- Bestehende Tests zu REQ-INS-01 und REQ-UI-01 bleiben unverändert grün.
- Playwright `e2e/listing-create.spec.ts` lädt zusätzlich eine PNG-Datei hoch und prüft die
  Bild-URL und die Anzeige auf der Detailseite.
