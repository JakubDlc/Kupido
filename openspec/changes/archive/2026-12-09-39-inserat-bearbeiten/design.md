# Design

## Kontext

`Listing.SellerId` (Guid, Pflicht, FK auf `Users`, `ON DELETE RESTRICT`) und `[Authorize]` auf `POST /api/listings` kommen aus #55 (PR #57). Authentifizierung (JWT, `User`) und der Test-User-Helper sind gemerged, Favoriten nutzen bereits `User.TryGetUserId`. Die Schichten sind Controller → Service → Repository, Fehler sind ProblemDetails.

## Ziele / Nicht-Ziele

**Ziele:**
- Ein Inserat gehört dem Benutzer, der es angelegt hat, und nur dieser darf es bearbeiten.
- Fremde Inserate werden mit 403 abgewiesen, ohne Daten zu ändern.

**Nicht-Ziele:**
- Löschen/Verkauft-Markieren (REQ-INS-03), Detailseite/UI (REQ-INS-04).
- Änderungen am Anlegen oder am Datenmodell; beides liegt bei REQ-INS-01 (#55).

## Entscheidungen

### Endpunkt

| Methode | Route | Erfolg | Fehler |
|---|---|---|---|
| `PUT` | `/api/listings/{id}` | 200 mit aktualisiertem `ListingDto` | 400 Validierung, 401 nicht eingeloggt, 403 fremdes Inserat, 404 nicht gefunden |

### Besitzer

Besitzer ist `Listing.SellerId` aus #55. Weil jedes Inserat einen Verkäufer hat, braucht die Besitzerprüfung keinen Sonderfall für Inserate ohne Besitzer. Ursprünglich war hier eine eigene nullable Spalte mit `SetNull` geplant; sie wurde beim Abgleich mit `main` verworfen.

### Autorisierung

Die Prüfung liegt im Service, nicht im Controller: `UpdateAsync` lädt das Inserat, liefert `NotFound`, wenn es fehlt, `Forbidden`, wenn `SellerId` nicht dem angemeldeten Benutzer entspricht, sonst aktualisiert es die Felder und speichert. Der Controller bildet das Ergebnis auf 404/403/200 ab. `[Authorize]` sorgt für 401 ohne Login.

### DTOs und Validierung

`UpdateListingRequest` nutzt dieselben Regeln wie `CreateListingRequest` (Pflichtfelder, Preis 0,01–1.000.000, höchstens 5 Bilder). Die Antwort ist das `ListingDto` aus `main` (inkl. `sellerId`).

### Datenbank

Keine Migration; Spalte, Fremdschlüssel und Index liefert `AddListingSeller` aus #55. `docker-compose.yml` unverändert.

## Risiken / Trade-offs

- [Vollständiges Ersetzen per PUT] → alle Felder müssen mitgegeben werden; ein partielles PATCH ist nicht Teil der Anforderung.
