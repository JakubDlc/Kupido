# Design

## Kontext

`Listing` hat auf `main` keinen Besitzer. Authentifizierung (JWT, `User`) und der Test-User-Helper sind gemerged, Favoriten nutzen bereits `User.TryGetUserId`. Die Schichten sind Controller → Service → Repository, Fehler sind ProblemDetails.

## Ziele / Nicht-Ziele

**Ziele:**
- Ein Inserat gehört dem Benutzer, der es angelegt hat, und nur dieser darf es bearbeiten.
- Fremde Inserate werden mit 403 abgewiesen, ohne Daten zu ändern.

**Nicht-Ziele:**
- Löschen/Verkauft-Markieren (REQ-INS-03), Detailseite/UI (REQ-INS-04).
- Änderung des bestehenden Anlege-Verhaltens: `POST /api/listings` bleibt ohne Login möglich, damit REQ-INS-01 unverändert bleibt.

## Entscheidungen

### Endpunkt

| Methode | Route | Erfolg | Fehler |
|---|---|---|---|
| `PUT` | `/api/listings/{id}` | 200 mit aktualisiertem `ListingDto` | 400 Validierung, 401 nicht eingeloggt, 403 fremdes Inserat, 404 nicht gefunden |

### Besitzer

`Listing.SellerId (Guid?)` mit Fremdschlüssel auf `Users` und `OnDelete(SetNull)`, Index auf `SellerId`. Nullable, weil Inserate aus der Zeit vor REQ-INS-02 und anonyme Anlagen keinen Besitzer haben. Beim Anlegen setzt der Controller die User-Id aus den Claims, sofern ein Benutzer angemeldet ist (`ListingService.CreateAsync(Guid? sellerId, ...)`).

### Autorisierung

Die Prüfung liegt im Service, nicht im Controller: `UpdateAsync` lädt das Inserat, liefert `NotFound`, wenn es fehlt, `Forbidden`, wenn `SellerId` nicht dem angemeldeten Benutzer entspricht, sonst aktualisiert es die Felder und speichert. Der Controller bildet das Ergebnis auf 404/403/200 ab. `[Authorize]` sorgt für 401 ohne Login.

### DTOs und Validierung

`UpdateListingRequest` nutzt dieselben Regeln wie `CreateListingRequest` (Pflichtfelder, Preis 0,01–1.000.000, höchstens 5 Bilder). `ListingDto` bleibt unverändert; der Besitzer wird nicht nach außen gegeben.

### Datenbank

Migration `AddListingSeller`: Spalte `SellerId uuid NULL`, Fremdschlüssel `FK_Listings_Users_SellerId`, Index `IX_Listings_SellerId`. `docker-compose.yml` unverändert.

## Risiken / Trade-offs

- [Nullable Besitzer] → anonym angelegte Inserate kann niemand bearbeiten; das Schließen dieser Lücke gehört zu REQ-INS-01 und nicht zu diesem Issue.
- [Vollständiges Ersetzen per PUT] → alle Felder müssen mitgegeben werden; ein partielles PATCH ist nicht Teil der Anforderung.
