# Design

## Kontext

Auf `main` gibt es kein Fachmodell und keinen Datenbankzugriff; #12 (JWT-Authentifizierung, User-Entität) ist noch nicht gemerged. Die Umsetzung darf nur REQ-INS-01 abdecken, muss aber als Grundlage für REQ-INS-02/03/04 und die Module Suche, Favoriten und Nachrichten taugen. Konventionen laut AGENTS.md: Controller → Service → Repository, nach außen nur DTOs, Fehler als ProblemDetails.

## Ziele / Nicht-Ziele

**Ziele:**
- Pflichtfelder und Bildgrenze serverseitig prüfen, damit kein unvollständiges Inserat in der Datenbank landet.
- Schlankes, erweiterbares Listing-Modell.

**Nicht-Ziele:**
- Keine Authentifizierung, kein Besitzer, keine Bearbeitung/Löschung (REQ-INS-02/03).
- Kein Datei-Upload; Bilder sind URLs.

## Entscheidungen

### Endpunkt

| Methode | Route | Erfolg | Fehler |
|---|---|---|---|
| `POST` | `/api/listings` | 201 mit `ListingDto` und `Location: /api/listings/{id}` | 400 bei fehlendem Pflichtfeld, leerem Text oder mehr als 5 Bildern |

### DTOs

- `CreateListingRequest { Title, Description, Price, Category, Location, Condition, ImageUrls? }` mit DataAnnotations: `[Required]` auf allen sechs Pflichtfeldern, `[Range(0.01, 1_000_000)]` auf dem Preis (fehlender Preis ist 0 und wird dadurch abgelehnt), `[MaxLength(5)]` auf `ImageUrls`.
- `ListingDto` gibt ausschließlich DTO-Daten zurück, nie die Entity.

### Datenmodell

Entität `Listing`: `Id (Guid)`, `Title`, `Description`, `Price (decimal)`, `Category`, `Location`, `Condition`, `ImageUrls (List<string>)`, `CreatedAt (DateTimeOffset)`. Preis mit `numeric(10,2)`, Bildliste als `jsonb`-Primitive-Collection, Längen laut DTO begrenzt. Migration `CreateListings`.

`SellerId` fehlt bewusst: Ohne Authentifizierung aus #12 gäbe es keinen verlässlichen Besitzer. Das Feld kommt mit REQ-INS-02/03, sobald #12 auf `main` ist.

### Schichten

`ListingsController` (keine Logik) → `IListingService` (Validierung ergänzend zu DataAnnotations, Mapping, `CreatedAt`) → `IListingRepository` (EF Core, `AddAsync` + `SaveChangesAsync`).

### Migrationen beim Start

Die API wendet ausstehende Migrationen beim Start an, sofern eine Verbindungszeichenfolge konfiguriert ist (`Database.IsRelational()`). `docker compose up` setzt `ConnectionStrings__DefaultConnection` und legt die Tabelle damit an; Test-Hosts ohne diese Konfiguration (Health-Tests) und der InMemory-Provider überspringen den Schritt.

## API / Datenbank / Compose

- Endpunkt siehe Tabelle; Entität `Listing`; Migration `CreateListings`.
- `docker-compose.yml` unverändert; die Verbindungszeichenfolge kommt weiterhin aus `ConnectionStrings__DefaultConnection`.

## Risiken / Trade-offs

- [Kein Besitzer am Inserat] → REQ-INS-02/03 können erst nach #12 aufsetzen; bis dahin ist das Feld nicht befüllbar.
- [Bilder als URLs] → kein Upload, aber die Bildgrenze aus der Anforderung ist prüfbar.
- [Automatische Migration beim Start] → bequem für Demo/Compose, für Produktion später durch kontrollierte Migrationen zu ersetzen.
