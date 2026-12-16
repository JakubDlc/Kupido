# Design

## Kontext

`Listing.ImageUrls` ist eine `jsonb`-Liste von Strings. Inserate haben mit `SellerId` (#55) einen
Besitzer; die Schichten sind Controller → Service → Repository, Fehler sind ProblemDetails.
Das Frontend leitet `/api/*` an das Backend weiter, daher werden Bilder unter `/api/images`
ausgeliefert.

## Ziele / Nicht-Ziele

**Ziele:**
- Bilder sicher hochladen und entfernen, nur durch den Besitzer.
- Format am Inhalt prüfen, Größe und Anzahl begrenzen.
- Persistenter Speicher im Docker-Volume, Dateien über feste URLs in `ImageUrls`.

**Nicht-Ziele:**
- Oberfläche (Folge-Issue), Aufräumen bei `PUT`, Virenscan, Bildbearbeitung.

## Entscheidungen

### Endpunkte

| Methode | Route | Erfolg | Fehler |
|---|---|---|---|
| `POST` | `/api/listings/{id}/images` (multipart, Feld `file`) | 201 mit aktualisiertem `ListingDto` | 400 Validierung, 401 nicht eingeloggt, 403 fremdes Inserat, 404 nicht gefunden |
| `DELETE` | `/api/listings/{id}/images/{imageId}` | 204 | 401, 403, 404 (Inserat oder Bild) |

### Format- und Größenprüfung

`ImageContentInspector` prüft die Magic Bytes: JPEG (`FF D8 FF`), PNG-Signatur und WebP
(`RIFF` … `WEBP`). Endung und Content-Type des Uploads werden ignoriert; SVG und andere Inhalte
werden abgelehnt. Grenzen: 5 MB pro Bild, 5 Einträge in `ImageUrls` pro Inserat. Bei Verstoß
wird nichts gespeichert.

### Speicherung und Auslieferung

`LocalImageStorage` schreibt die Datei als `{imageId:N}.{jpg|png|webp}` in den konfigurierten
Pfad (`ImageStorage:Path`, in Compose `/app/uploads` auf dem Volume `kupido-images`). Die
öffentliche URL ist `/api/images/{dateiname}` und wird an `ImageUrls` angehängt. Beim Löschen
prüft der Speicher, dass die URL zu `/api/images/` gehört und der Dateiname dem GUID-Muster
entspricht; externe URLs werden nie angefasst. Beim Löschen eines Inserats werden die Dateien
nach erfolgreichem Speichern der Löschung entfernt (ein 409 wegen Konversationen lässt sie
unberührt). Die Dateien werden per Static Files unter `/api/images` ausgeliefert.

### Autorisierung

Wie bei den bestehenden Inserat-Endpunkten prüft der Service die Besitzer-ID und liefert
Statuswerte; `[Authorize]` sorgt für 401 ohne Login. Der Controller bildet die Statuswerte auf
ProblemDetails ab.

### Datenbank

Keine Migration: `ImageUrls` bleibt `jsonb` und enthält jetzt auch die verwalteten URLs.

### docker-compose

Das Backend bekommt `ImageStorage__Path=/app/uploads` und das benannte Volume
`kupido-images:/app/uploads`. Das Dockerfile legt `/app/uploads` mit Eigentümer `app` an, damit
der nicht-root-Benutzer in ein neues Volume schreiben kann.

## Risiken / Trade-offs

- [Uploads werden im Speicher gelesen] → bei maximal 5 MB pro Anfrage unkritisch.
- [Umbenannte Originale werden nicht aufbewahrt] → gewollt, verhindert Pfade aus Benutzereingaben.
- [PUT entfernt URLs ohne Datei-Löschung] → bewusst außerhalb des Scopes dieses Issues.
