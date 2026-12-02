# Angular-App-Rahmen

REQ-UI-01 · Issue [#3](https://github.com/JakubDlc/Kupido/issues/3) · [OpenSpec-Change](../openspec/changes/3-frontend-shell)

Die Angular-Anwendung verwendet Standalone-Komponenten. Der Kopf- und Fußbereich umschließen den Router-Auslass in allen Ansichten. Die Routen laden ihre Zielkomponenten bei Bedarf.

```mermaid
flowchart TD
    Start["src/main.ts"] --> Config["app.config.ts"]
    Config --> App["App"]
    Config --> Routes["app.routes.ts"]
    App --> Header["Header und Navigation"]
    App --> Main["Hauptinhalt mit RouterOutlet"]
    App --> Footer["Footer"]
    Auth["Auth-Signal"] --> Header
    Routes --> Main
    Main --> Feature["Lazy geladenes Feature"]
    Tokens["Globale Design-Tokens in styles.css"] --> App
    Tokens --> Feature
```

## Feature-Integration

| Team | Vorbereitete Routen |
| --- | --- |
| A | `/login`, `/register`, `/profile`, `/my-listings` |
| B | `/listings/create`, `/listings/:id`, `/listings/:id/edit` |
| C | `/` mit vorbereiteter Inseratübersicht |
| D | `/messages`, `/messages/:id`, `/favorites` |

Jedes Team ersetzt den zugehörigen Platzhaltereintrag in `frontend/src/app/app.routes.ts` durch einen `loadComponent`- oder `loadChildren`-Eintrag. Konkrete Pfade wie `listings/create` stehen vor parametrisierten Pfaden. Die Wildcard steht am Ende. Beim Hosting führt der SPA-Fallback direkte Frontend-Aufrufe zur `index.html`.

Auth kann in den Application-Providern `{ provide: NAVIGATION_SIGNED_IN, useFactory: () => inject(AuthService).signedIn }` registrieren, wobei `signedIn` ein `Signal<boolean>` ist. Der Standardwert sorgt für Gastnavigation. Auth ist für die Quelle des Signals, Routen-Guards sowie Token und Session zuständig.

## Design und Barrierefreiheit

Die Shell verwendet ein vorläufiges grünes Branding und zentrale CSS-Variablen für Farbpalette, Schriftgrößen, Schriftgewichte, Abstände und Konturen. Der mobile Header klappt die Navigation unterhalb von 60 rem ein. Die Menütaste meldet ihren Zustand über `aria-expanded`. Escape schließt das Menü und setzt den Fokus zurück. `Tab` am Seitenanfang erreicht den Sprunglink zum Hauptinhalt. Header, Hauptinhalt und Footer sind über native Landmark-Elemente zugänglich.

## Tests ausführen

```bash
cd frontend
npm ci
npm run build
npm test -- --watch=false
npx playwright install chromium
npm run test:e2e
```

Mit installiertem System-Chromium lässt sich der Download durch `PLAYWRIGHT_CHROMIUM_EXECUTABLE=/usr/bin/chromium npm run test:e2e` ersetzen. Die Tests starten für sich einen Devserver auf Port 4201.

| REQ-ID | Szenario | Test |
| --- | --- | --- |
| REQ-UI-01 | Navigation auf sechs Bildschirmbreiten | `frontend/e2e/shell.spec.ts` · `responsive shell is usable at …px` |
| REQ-UI-01 | Mobile Navigation mit Tastatur | `frontend/e2e/shell.spec.ts` · `mobile menu supports keyboard navigation and Escape` |
| REQ-UI-01 | Authentifizierter Navigationszustand | `frontend/src/app/layout/header/header.spec.ts` · `updates guest navigation when Auth reports a signed-in user` |
| REQ-UI-01 | Vorbereitete und unbekannte URLs | `frontend/e2e/shell.spec.ts` · `feature routes and fallback resolve on direct navigation` |

Lokale Verifikation erfolgte mit Angular CLI 21.2.31, Node 26.13.1, npm 12.2.2 und System-Chromium. Der Build und ein Angular-Test waren erfolgreich. Chromium bestand acht Browser-Tests bei 375, 390, 768, 1024, 1440 und 1920 px sowie für Tastatur und Routen. Die gemeinsame Verifikation steht im folgenden Abschnitt.

## Gemeinsamer Compose-Test

Am 2. Dezember 2026 wurde die Shell aus `a630b3f` mit der Compose-Umgebung aus `41349d1` in einem temporären Verzeichnis zusammen geprüft. Die Compose-Dateien gehören zu Issue #6. Das isolierte Projekt verwendete Rootless Docker, Port 18080 und ein frisches PostgreSQL-Volume.

- `docker compose config --quiet`, `docker compose build` und `docker compose up -d --wait --wait-timeout 120` waren erfolgreich.
- `docker compose ps` zeigte drei gesunde Dienste. Alle hatten null Neustarts.
- `scripts/smoke-compose.sh` bestätigte Frontend, API, PostgreSQL, Volume, Angular-Deep-Link und API-404.
- Der .NET-Release-Build und beide xUnit-Tests aus Issue #6 waren erfolgreich.

Nach der Prüfung wurden die Testdienste gestoppt. Das Volume blieb erhalten. Diese Nachweise stammen aus der lokalen Verifikation.

## Präsentation der Shell

1. Starte lokal im Ordner `frontend` mit `npm start` und öffne `http://localhost:4200/`.
2. Öffne die Entwicklerwerkzeuge und stelle 375 px Breite ein. Zeige Menü, Merkliste und den Sprunglink. Öffne das Menü per Tastatur und schließe es mit Escape.
3. Richte im Desktopformat den Blick auf die gemeinsame Navigation. Demonstriere einen direkten Aufruf von `/listings/42/edit` und anschließend von `/unbekannt`. Die Ansichten zeigen, wo das Team seine Features integriert.
4. Öffne Issue #3, die Delta-Spec und den gleichnamigen Browser-Test. Zeige anhand des 375-px-Falls, wie Szenario, REQ-ID und Test zusammenhängen.

Screenshots aus Chromium mit [Desktop bei 1440 px](screenshots/kupido-shell-desktop.png) und [Mobil bei 375 px mit offenem Menü](screenshots/kupido-shell-mobile.png).

Die Produktionsabhängigkeiten meldeten bei `npm audit --omit=dev` keine Befunde. Die vollständige Prüfung meldete 10 moderate und einen hohen Befund im Werkzeugbaum der Angular-CLI. `npm audit fix --package-lock-only` ergab keine kompatible Änderung am Lockfile.
