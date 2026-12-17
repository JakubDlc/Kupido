# Demo-Daten für Kupido

Issues #8, #90, #102 · REQ-NF-04 · OpenSpec `8-demo-data`, `90-demo-seed`

Die versionierte [Vorlage](../demo/kupido-demo.json) enthält zehn fiktive Konten, sieben Kategorien und 42 Inserate in sieben österreichischen Orten. Preise sind in Eurocent gespeichert. `0` steht für ein kostenloses Angebot. Zustände reichen von `like-new` bis `fair`. 35 Angebote enthalten insgesamt 42 lokale Beispielfotos. Für die übrigen sieben zeigt Kupido „Kein Foto verfügbar“.

## Lokal prüfen

Vom Repository-Stamm aus ausführen:

```bash
node --test demo/kupido-demo.test.mjs
openspec validate demo-product-photos --strict
```

Der erste Test prüft Anzahl, Orte, Zustände, Preisformat und die Verwendung aller Konten und Kategorien. Der zweite Test prüft eindeutige Schlüssel, Referenzen und den Aufbau der fiktiven Konten. Der dritte prüft WebP-Dateien, eindeutige Inhalte, Zuordnung und Quellen.

## Import beim Start einschalten

Seit #90 spielt das Backend die Vorlage beim Start in die Datenbank ein. Das passiert nur, wenn der Import bewusst eingeschaltet ist, und **nie in Production** (`KUPIDO_ENVIRONMENT=Production`).

1. `.env.example` nach `.env` kopieren (falls noch nicht geschehen) und dort setzen:

   ```bash
   KUPIDO_SEED_DEMO=true
   KUPIDO_DEMO_PASSWORD=<eigenes-Passwort-mindestens-8-Zeichen>
   ```

   Das Passwort steht nur in deiner lokalen `.env` (von Git ignoriert), nie im Repository. Ohne Passwort oder mit weniger als acht Zeichen importiert das Backend nichts und schreibt eine Warnung ins Log.

2. Starten:

   ```bash
   docker compose up --build
   ```

   Im Backend-Log steht `Demo-Daten importiert: 10 Konten und 42 Inserate neu angelegt.` Bei jedem weiteren Start werden vorhandene Daten erkannt und nicht doppelt angelegt (`0 Konten und 0 Inserate`).

3. Für einen frischen Stand mit leerer Datenbank: `docker compose down -v && docker compose up --build`.

Ohne `.env` ist der Import aus (`KUPIDO_SEED_DEMO` ist standardmäßig `false`).

## Als Demo-User einloggen

Unter **http://127.0.0.1:8080/login** mit einer der zehn Adressen aus der Vorlage anmelden:

| Konto | E-Mail |
|---|---|
| Demo Konto 01 | `kupido-demo-01@example.invalid` |
| … | … |
| Demo Konto 10 | `kupido-demo-10@example.invalid` |

Passwort ist für alle Konten der Wert von `KUPIDO_DEMO_PASSWORD` aus deiner `.env`. Jedes Konto besitzt mehrere Inserate und kann sie unter „Meine Inserate“ bearbeiten. Mit einem zweiten Demo-Konto lassen sich Merkliste und Nachrichten zeigen.

Hat sich jemand vorher selbst mit einer Demo-Adresse registriert, bleibt dieses Konto samt Passwort unverändert; die Demo-Inserate werden ihm zugeordnet.

## Wie der Import arbeitet

| Vorlage | Datenbank |
|---|---|
| `key` | stabile Id (aus dem Key abgeleitet); daran erkennt der Import vorhandene Daten |
| `email`, `displayName` | E-Mail und Name des Kontos, Passwort als BCrypt-Hash wie bei der Registrierung |
| `sellerKey` | Verkäufer des Inserats |
| `priceCents` | Preis in Euro (`priceCents / 100`), `0` = gratis |
| `categoryKey` | Kategoriename, z. B. `Elektronik` |
| `condition` | `like-new` → „Wie neu“, `very-good` → „Sehr gut“, `good` → „Gut“, `fair` → „Gebraucht“ |
| `images` | Dateinamen aus `demo/images` in Galeriereihenfolge → `ImageUrls` |

Compose bindet die Vorlage schreibgeschützt nach `/app/demo/kupido-demo.json` in den Backend-Container ein. Wer das Backend ohne Compose startet (`dotnet run`), setzt `DemoData__Enabled=true`, `DemoData__Password=…` und `DemoData__Path=<Repo>/demo/kupido-demo.json`.

Die Tests dazu stehen in `backend/Kupido.Tests/DemoDataSeederTests.cs` (`dotnet test backend --filter "Req=REQ-NF-04"`).

## Offline-Fotos (#102, REQ-INS-05, REQ-NF-04)

Compose bindet auch `demo/images` schreibgeschützt ein. Der Seeder schreibt über `IImageStorage` ins Volume `kupido-images`. Die Anwendung lädt nur lokale URLs unter `/api/images/`. Für die Präsentation Images und Repository vorab bereitstellen. Auf einer alten Demo ergänzt der Import Fotos bei leerer Galerie, passender Demo-ID, passendem Verkäufer und unverändertem Titel und Beschreibung. Das gilt auch nach manuellem Entfernen des letzten Fotos. Bestehende Galerien bleiben erhalten.

Die [zentrale Quellenliste](../frontend/public/demo-image-credits.html) ist im Footer offline erreichbar. Sie nennt je Datei Original, Urheber, Lizenz und Änderungen. Beispielbilder illustrieren das Produkt. Maße, Material, Zustand und Lieferumfang stammen aus der Vorlage. So ist etwa die Sichtblende der Webcam nicht abgebildet. Für diese Angebote fand sich auf Wikimedia Commons kein ausreichend passendes frei nutzbares Motiv.

| Angebot | Grund für die Lücke |
|---|---|
| Nachttische | Kein passendes Paar aus Kiefer mit je einer Schublade |
| Fahrradtaschen | Kein gut erkennbares Paar mit Rollverschluss und Gepäckträgerhaken |
| Leinenhemd | Farbe und Stoff der gefundenen Hemden passen nicht zusammen |
| Kurzhanteln | Runde Gewichte oder andere Gewichtsklasse statt 5-kg-Sechskantpaar |
| Glaskaraffe | Edelstahlverschluss fehlt |
| Kaffeemühle | Antike Tischmühlen statt kompakter Handmühle mit Auffangbecher |
| Edelstahltopf | Glasdeckel oder Edelstahlkörper fehlt bzw. ist nicht erkennbar |

Für den Neustarttest in einer isolierten Demo mit exportiertem `KUPIDO_SEED_DEMO=true` und Demo-Passwort nach `docker compose up -d --build --wait` das Skript `bash scripts/smoke-demo-images.sh` ausführen. Es benötigt die Frontend-Abhängigkeiten und Playwright Chromium, startet das Backend neu und aktualisiert die Screenshots [Übersicht](screenshots/demo-overview.jpg), [Galerie](screenshots/demo-listing-klappfahrrad.jpg) und [Mobilansicht](screenshots/demo-listing-kopfhoerer.jpg). Die Bildnachweise gelten auch für die Screenshots.
