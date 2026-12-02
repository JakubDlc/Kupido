# Kupido lokal starten

`REQ-NF-04` gehört zu Issue [#6](https://github.com/JakubDlc/Kupido/issues/6) und zum OpenSpec-Change [6-compose](../openspec/changes/6-compose/).

## Start mit Docker

Mit installiertem Docker und Compose-Plugin genügt im Repository:

```bash
docker compose up
```

Kupido ist unter **http://127.0.0.1:8080** erreichbar. Der technische API-Endpunkt **http://127.0.0.1:8080/api/health** antwortet mit `Healthy`. Angular verwendet gemeinsame relative API-Pfade unter `/api/`. Ein direkter Einstieg unter **http://127.0.0.1:8080/login** lädt dieselbe Angular-Anwendung.

```mermaid
flowchart LR
  Browser -->|"HTTP 127.0.0.1:8080"| Frontend["Frontend • NGINX + Angular"]
  Frontend -->|"/api/* → backend:8080"| Backend["Backend • ASP.NET Core"]
  Backend -. "DB-Verbindung für EF Core vorbereitet" .-> Postgres["db • PostgreSQL:5432"]
  Postgres --- Volume[("postgres-data")]
```

NGINX liefert die Produktionsdateien aus und verarbeitet Angular-Deep-Links. Compose wartet auf PostgreSQL am TCP-Port und auf die API am HTTP-Health-Endpunkt. Nur der Frontend-Port ist am Host geöffnet und an Loopback gebunden.

## Lokale Anpassungen

Für einen anderen Host-Port kann `.env.example` nach `.env` kopiert und `KUPIDO_PORT` geändert werden. Git ignoriert `.env`. Die PostgreSQL-Werte sind Entwicklungsdefaults. Verwende für ein neues lokales Volume bei Bedarf eigene Werte. PostgreSQL wendet die Initialisierungsvariablen nur bei einem leeren Datenverzeichnis an. Bei einer bestehenden Datenbank erfordert ein Wechsel dieser Werte eine separate PostgreSQL-Änderung.

`ConnectionStrings__DefaultConnection` stellt dem Backend die Verbindungsdaten bereit. Person B kann die Verbindungszeichenkette mit EF Core verbinden und die Migrationsstrategie ergänzen, sobald das fachliche Datenmodell verfügbar ist. Die API hat aktuell einen technischen Health-Endpunkt für die Anwendung. Der Smoke-Test überprüft PostgreSQL unabhängig davon.

## Prüfung und Live-Demo

```bash
docker compose config --quiet
docker compose build
docker compose up -d --wait --wait-timeout 90
docker compose ps
./scripts/smoke-compose.sh
```

Zeige die drei gesunden Dienste, die Startseite, einen Deep-Link und die Antwort unter `/api/health`. Das Skript prüft zusätzlich einen API-404, eine authentifizierte PostgreSQL-Abfrage und den persistenten Mount.

`docker compose stop` beendet die Dienste und erhält die Daten. `docker compose down` entfernt die Container und das Netzwerk und erhält das benannte Datenbankvolume.

## Ohne Docker am Backend arbeiten

Voraussetzung ist das .NET-10-SDK mit ASP.NET Core Runtime und Targeting Pack.

```bash
dotnet build backend --configuration Release
dotnet test backend --configuration Release
dotnet run --project backend/Kupido.Api -- --urls http://127.0.0.1:5080
```

Die technische API ist dabei unter **http://127.0.0.1:5080/api/health** erreichbar.

## Lokaler Prüfnachweis

Am 2. Dezember 2026 wurden die Compose-Konfiguration, beide Image-Builds und der gemeinsame Start ausgeführt. Beim Test mit einem neuen Compose-Projektnamen wurden das PostgreSQL-Volume und die drei Dienste frisch erstellt. Alle drei Meldungen aus `scripts/smoke-compose.sh` waren erfolgreich und alle Container waren gesund bei jeweils null Neustarts. Ein Chromium-Test auf 375 px hat `/login` geladen und aus dem Browser `/api/health` erfolgreich als Same-Origin-Anfrage abgerufen.

Der lokale System-Daemon war für das Benutzerkonto nicht zugänglich. Der Test lief deshalb in einem isolierten Rootless-Docker-Daemon mit Docker 29.9.3 und Compose 5.7.1. Die erste Rootless-Konfiguration mit VFS erschöpfte den Platz im temporären Dateisystem. Der erneute Test mit Overlay2 auf dem Benutzerdateisystem lief erfolgreich. Die Testdienste des frisch angelegten Projekts wurden gestoppt und das Volume blieb erhalten.

Mit dem separat installierten .NET SDK 10.0.401 liefen der Release-Build und beide xUnit-Integrationstests erfolgreich. Coverlet erzeugte einen Cobertura-Bericht. Eine fachliche Service-Schicht ist im technischen Grundgerüst noch nicht vorhanden.

## Integration auf main

Der ursprüngliche Draft [#11](https://github.com/JakubDlc/Kupido/pull/11) wurde in den Angular-Branch gemergt, nachdem dessen PR [#10](https://github.com/JakubDlc/Kupido/pull/10) bereits in main lag. Der Integrations-Diff zu main umfasst die Compose-Dateien und das technische Backend aus Issue #6. Das Angular-Projekt stammt aus dem bereits gemergten Issue #3.

Auf dem gemeinsamen Stand mit main `b3dbe66` wurden Angular-Build, ein Angular-Test und acht Chromium-Tests erfolgreich wiederholt. .NET Release-Build und beide xUnit-Tests waren erfolgreich. Beide Container-Images wurden gebaut. Das isolierte Projekt auf Port 18081 verwendete ein frisches Volume. Drei Dienste waren gesund und hatten null Neustarts. Alle drei Compose-Smoke-Szenarien bestanden. Die Testdienste wurden anschließend gestoppt und das Volume blieb erhalten.
