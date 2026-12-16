# Design

## Kontext

`Listing` enthält `SellerId` (Pflicht, FK auf `Users`) und `Seller` als Navigationseigenschaft; `User.Name` kommt aus REQ-USR-01 (#48) und ist dort auf 100 Zeichen begrenzt. `ListingService` arbeitet mit `IListingRepository` und `IUserRepository`, Fehler sind ProblemDetails, die Schichten sind Controller → Service → Repository. Im Frontend sind `ApiClient`, `authGuard` und die UI-Bausteine (`UiImage`, `UiPrice`, `UiBadge`, `UiSpinner`, `UiAlert`) vorhanden; `listings/:id` ist noch ein geschützter Platzhalter.

## Ziele / Nicht-Ziele

**Ziele:**

- Ein Inserat ist ohne Login als Detailseite aufrufbar.
- Die Detailseite zeigt Bilder, alle Inseratsdaten und den Verkäufernamen.
- Unbekannte Inserate liefern 404 und eine verständliche Meldung.

**Nicht-Ziele:**

- Suche, Übersichtsliste, Favoriten und Kontaktaufnahme von der Detailseite aus.
- Profilseite des Verkäufers oder Kontaktdaten (E-Mail, Telefon).
- Änderungen an Inseraten von der Detailseite aus.

## Entscheidungen

### Endpunkt

| Methode | Route                  | Erfolg                          | Fehler                                              |
|---------|------------------------|---------------------------------|-----------------------------------------------------|
| `GET`   | `/api/listings/{id}`   | 200 mit `ListingDetailDto`      | 404 unbekanntes Inserat, 400 ungültige ID (Routing) |

Der Endpunkt trägt `[AllowAnonymous]`, damit die Öffentlichkeit explizit im Code steht, und verwendet `{id:guid}`. `GET /api/listings/mine` bleibt wegen der Routenbeschränkung unberührt.

### DTO

Neuer `ListingDetailDto` mit denselben Feldern wie `ListingDto` plus `sellerName`. `ListingDto` bleibt unverändert, damit Listen-, Anlege- und Bearbeitungsantworten keinen zusätzlichen Join brauchen und bestehende Clients unverändert bleiben. Der `sellerName` ist `User.Name`; ein leerer Name (Konto ohne Profilpflege) wird als leerer String geliefert und im Frontend als „Unbekannter Verkäufer“ angezeigt. Die E-Mail-Adresse wird bewusst nicht als Ersatzname verwendet, weil sie nicht öffentlich sein soll.

### Abfrage

`IListingRepository.GetByIdWithSellerAsync` lädt das Inserat per `AsNoTracking` mit `Include(listing => listing.Seller)`. Der Service bildet `null` auf `NotFound` ab; der Controller antwortet mit dem bestehenden `NotFoundProblem` als ProblemDetails. Es gibt keine Schemaänderung und keine Migration.

### Angular

Neue Route `/listings/:id` lädt `ListingDetailPage` ohne `authGuard`; `listings/create` und `listings/:id/edit` bleiben geschützt. Die Seite liest die ID aus `ActivatedRoute`, ruft `ListingService.getById` auf und zeigt Lade-, Fehler- und Erfolgszustand. Fehler werden zusätzlich zur globalen Benachrichtigung lokal angezeigt; dafür wird der API-Aufruf mit `notifyOnError: false` ausgeführt, damit die Meldung nicht doppelt erscheint. Bilder werden über `UiImage` mit Alt-Text gerendert; bei fehlenden URLs greift der vorhandene „Kein Foto verfügbar“-Platzhalter.

### Docker/Vergabe

Keine neuen Services, Ports oder Umgebungsvariablen. Es genügen die bestehenden Migrationen.

## Risiken / Trade-offs

- [Zwei Listing-DTOs] → `ListingDetailDto` dupliziert Felder. Das ist gewollt, weil nur die Detailabfrage den Verkäufernamen braucht und die Liste sonst einen zusätzlichen Join bekommen würde.
- [Leerer Verkäufername] → Konten ohne gepflegtes Profil haben keinen Namen. Die Oberfläche zeigt einen neutralen Platzhalter statt einer E-Mail-Adresse; die Pflege des Namens bleibt Aufgabe von REQ-USR-01.
- [Verkaufte Inserate] → Die Detailseite bleibt auch für verkaufte Inserate erreichbar und kennzeichnet sie mit einem Badge. Ein Ausblenden wäre eine neue Anforderung.
