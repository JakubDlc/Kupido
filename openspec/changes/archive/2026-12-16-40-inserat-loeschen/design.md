# Design

## Kontext

`Listing.SellerId` (Guid, Pflicht, FK auf `Users`, `ON DELETE RESTRICT`) und die Besitzerprüfung in `ListingService.UpdateAsync` kommen aus REQ-INS-02 (#39). Die Schichten sind Controller → Service → Repository, Fehler sind ProblemDetails, Authentifizierung läuft über JWT und `User.TryGetUserId`. Favoriten verweisen mit `ON DELETE CASCADE` auf `Listings`.

## Ziele / Nicht-Ziele

**Ziele:**

- Der Besitzer löscht sein Inserat; es ist danach über keine Abfrage auf `Listings` mehr erreichbar.
- Der Besitzer markiert sein Inserat als verkauft; der Zustand ist gespeichert und in der Antwort sichtbar.
- Fremde Inserate werden mit 403 abgewiesen, ohne Daten zu ändern.

**Nicht-Ziele:**

- Such-Endpunkte (REQ-SRCH-01 ff.) und Angular-Oberfläche (REQ-INS-04).
- Wiederherstellen, Archivieren oder Zurücknehmen der Verkauft-Markierung.

## Entscheidungen

### Endpunkte

| Methode  | Route                        | Erfolg                              | Fehler                                                                    |
|----------|------------------------------|-------------------------------------|---------------------------------------------------------------------------|
| `DELETE` | `/api/listings/{id}`         | 204 ohne Body                       | 401 nicht eingeloggt, 403 fremdes Inserat, 404 nicht gefunden              |
| `POST`   | `/api/listings/{id}/sold`    | 200 mit aktualisiertem `ListingDto` | 401 nicht eingeloggt, 403 fremdes Inserat, 404 nicht gefunden              |

„Als verkauft markieren" ist eine Zustandsänderung des Inserats, deshalb `POST` auf die Unterressource `sold` statt eines `PUT` mit vollem Request-Body. Der Aufruf ist idempotent: ein bereits verkauftes Inserat antwortet erneut mit 200.

### Löschen

Gelöscht wird physisch (`Listings.Remove` + `SaveChanges`), nicht per Soft-Delete. Damit ist die Anforderung „gelöschte Inserate erscheinen nicht mehr in der Suche" ohne Zusatzarbeit in jedem künftigen Such-Endpunkt erfüllt: Die Zeile existiert nicht mehr. Favoriten auf das Inserat räumt der Fremdschlüssel mit `ON DELETE CASCADE` ab; es bleiben keine verwaisten Einträge zurück.

### Verkauft-Markierung

Neue Spalte `Listings.IsSold` (`boolean NOT NULL DEFAULT false`). Ein boolesches Flag genügt für die Anforderung; ein eigener Status-Enum wäre erst nötig, wenn weitere Zustände (z. B. reserviert) dazukommen. `ListingDto` gibt das Flag als `isSold` aus, sodass Clients verkaufte Inserate kennzeichnen können. Suche und Bearbeiten bleiben unverändert: Verkaufte Inserate sind weiterhin gespeichert und editierbar.

### Autorisierung

Die Prüfung liegt wie bei REQ-INS-02 im Service: Inserat laden → `NotFound`, wenn es fehlt → `Forbidden`, wenn `SellerId` nicht dem angemeldeten Benutzer entspricht → sonst löschen bzw. markieren und speichern. Der Controller bildet das Ergebnis auf 204/200/403/404 ab, `[Authorize]` sorgt für 401 ohne Login.

### DTOs und Validierung

Kein neuer Request-Body: Beide Endpunkte identifizieren das Inserat nur über die Route. Die Antwort beim Verkaufen ist das bestehende `ListingDto`, erweitert um `isSold`.

## Risiken / Trade-offs

- [Physisches Löschen ist endgültig] → Ein versehentlich gelöschtes Inserat ist weg. Das entspricht der Anforderung; ein Papierkorb wäre ein eigener Change.
- [Löschen entfernt fremde Favoriten] → Die Merkliste anderer Benutzer verliert den Eintrag. Das ist gewollt, weil ein Favorit ohne Inserat keinen Inhalt hätte.
