# Design

## Kontext

`POST /api/listings` (REQ-INS-01) ist vorhanden, verlangt ein Bearer-Token und antwortet mit 201, `Location` und `ListingDto`. `CreateListingRequest` validiert Titel (≤ 100), Beschreibung (≤ 4000), Preis (0,01–1.000.000), Kategorie (≤ 50), Ort (≤ 100), Zustand (≤ 50) und höchstens fünf Bild-URLs; Pflichtfelder lehnen auch reine Leerzeichen ab. Im Frontend gibt es `ApiClient` (setzt Token, normalisiert Fehler zu `ApiError` mit `fieldErrors`), `NotificationService`, den `authGuard` und die UI-Bausteine `UiField`, `UiControl`, `UiButton`, `UiAlert`.

## Ziele / Nicht-Ziele

**Ziele:**

- Inserate lassen sich ohne API-Kenntnisse über die App anlegen.
- Ungültige Eingaben werden vor dem Absenden und nach einer 400-Antwort verständlich angezeigt.
- Nach dem Anlegen sieht der Benutzer sein Inserat.

**Nicht-Ziele:**

- Bearbeiten, Löschen, Verkaufen, Bild-Upload, Kategorienkatalog.
- Änderungen an der API oder am Datenmodell.

## Entscheidungen

### Endpunkt

| Methode | Route                | Erfolg                          | Fehler                                              |
|---------|----------------------|---------------------------------|-----------------------------------------------------|
| `POST`  | `/api/listings`      | 201 mit `ListingDto` und `Location` | 400 Validierung, 401 ohne Anmeldung             |

Es wird ausschließlich der bestehende Endpunkt genutzt; das Backend bleibt unverändert.

### Angular

- `ListingService.create(listing: CreateListing)` ruft `api.post<Listing>('listings', …)` auf. Die Komponente spricht nie direkt HTTP.
- Neue Standalone-Komponente `ListingCreatePage` in `features/listings/` mit Reactive Form. Ein Formular-`FormArray` hält die optionalen Bild-URLs; der Button „Bild-URL hinzufügen“ erscheint nur unter fünf Einträgen.
- Die Client-Validierung spiegelt `CreateListingRequest`: `required`, `maxlength`, `min`/`max` für den Preis, `pattern` für `http(s)://`-URLs und ein eigener Leerzeichen-Validator, weil die API reine Leerzeichen als fehlend behandelt.
- Der Aufruf nutzt `notifyOnError: false`; Fehler erscheinen stattdessen im Formular, damit die Meldung nicht doppelt als Toast und inline auftaucht. 400-Antworten werden über `ApiError.fieldErrors` auf die Formularfelder abgebildet (Groß-/Kleinschreibung und `$.`-Präfix der ProblemDetails-Schlüssel werden normalisiert).
- Nach Erfolg: Erfolgsmeldung über `NotificationService` und `router.navigate(['/listings', id])`.
- `saving()` sperrt den Submit-Button während des Requests; `UiButton` zeigt dabei den Busy-Zustand.
- Kategorie und Zustand sind Freitextfelder. Eine Dropdown-Liste würde einen Kategorienkatalog voraussetzen, den es weder in der API noch in der Suche gibt.

### Route

`listings/create` behält `authGuard` und wird von Platzhalter auf `loadComponent: ListingCreatePage` umgestellt. `listings/:id/edit` bleibt Platzhalter.

### Docker/Vergabe

Keine neuen Services, Ports oder Umgebungsvariablen.

## Risiken / Trade-offs

- [Freitext für Kategorie/Zustand] → Filter der Suche vergleichen exakt. Tippfehler erzeugen Werte, die kein Filter trifft; ein Katalog ist eine eigene Anforderung.
- [Keine Bildvorschau] → Nur URLs, keine Uploads. Vorschau wäre mit dem bestehenden `UiImage` nachrüstbar.
- [Doppelte Validierungsregeln] → Client und Server prüfen dieselben Grenzen. Der Server bleibt maßgeblich; die Client-Regeln verhindern nur unnötige Requests.
