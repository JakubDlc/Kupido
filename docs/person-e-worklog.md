# Arbeitsprotokoll · Person E

## Historischer Ausgangspunkt

Der saubere lokale Checkout und `origin/main` standen bei `97e71b1`. `git fetch origin` aktualisierte die Remote-Referenzen. Vorhanden waren AGENTS.md, der darauf verweisende CLAUDE.md, README, OpenSpec-Konfiguration, Skill-Kopien und ein Copilot-Setup-Workflow. `openspec list` und `openspec list --specs` meldeten keine Changes und Specs. Die Skill-Verzeichnisse unterschieden sich nur durch die OpenSpec-Zieldatei. GitHub meldete die beiden gemergten Setup-PRs #1 und #2, keine offenen PRs und keine Issues. Ein weiterer Remote-Branch enthielt Copilot-Integration. Fachimplementierungen von A bis D lagen auf den geprüften Remote-Branches noch nicht vor.

Lokal verfügbar waren Node 26.13.1, npm 12.2.2, .NET SDK 10.0.114, Docker 29.9.3 mit Compose 5.7.1, GitHub CLI 2.104.0, OpenSpec 1.16.0 und Chromium. Für das Projekt wurde Angular 21 mit Node 24 als CI- und Container-Ziel gewählt. Das Konto FeReiter hatte Schreibzugriff auf Git, jedoch weder Adminrechte noch die Berechtigung, den Projektstatus zu ändern.

## Issue-basierte Arbeit

Codex führte die Bestandsaufnahme aus, legte und verlinkte Issues und Branches, erstellte OpenSpec-Artefakte, schrieb Tests und implementierte den Code. Die unabhängigen Aufgaben liefen in separaten Git-Worktrees. Die Agents für App-Shell, Container und Demo-Vorlage haben jeweils nur den zugeteilten Change bearbeitet. Der GitHub-Proposal-Skill und GitHub-Apply-Skill wurden über ihre lokalen Anweisungen und die OpenSpec-CLI ausgeführt. Die Test- und PR-Dokumentation stammt ebenfalls von Codex. Der Stand der einzelnen Pull Requests ist in der Traceability verlinkt.

| Issue | Branch | OpenSpec-Change | Inhalt und Prüfpfad |
| --- | --- | --- | --- |
| [#3](https://github.com/JakubDlc/Kupido/issues/3) | `feature/3-frontend-shell` | `3-frontend-shell` | Layout, Routen, Browser-Screenshots und Integrationspunkte. `npm run build`, `npm test -- --watch=false`, `npm run test:e2e`. |
| [#4](https://github.com/JakubDlc/Kupido/issues/4) | `feature/4-ui-components` | `4-ui-components` | Komponenten, Formulare und Entwicklungsübersicht. Angular- und Browser-Tests. |
| [#5](https://github.com/JakubDlc/Kupido/issues/5) | `feature/5-api-client` | `5-api-client` | HttpClient, Dev-Proxy, Fehlerzuordnung und globale Meldungen. TestBed prüft HTTP und DOM. |
| [#6](https://github.com/JakubDlc/Kupido/issues/6) | `feature/6-compose` | `6-compose` | Nginx, Angular, technische .NET-API und PostgreSQL. `dotnet build backend`, `dotnet test backend`, Compose-Konfiguration und Smoke-Test. |
| [#7](https://github.com/JakubDlc/Kupido/issues/7) | `feature/7-ci-and-rules` | `7-ci-and-rules` | Workflow, Coverage-Prüfung, Review-Vorlage und Owner-Anleitung. `python3 -B -m unittest discover -s scripts -p 'test_service_coverage.py'`. |
| [#8](https://github.com/JakubDlc/Kupido/issues/8) | `feature/8-demo-data` | `8-demo-data` | Österreichische Seed-Vorlage. `node --test demo/kupido-demo.test.mjs` prüft Inhalt und Beziehungen. |

Die Changes enthalten ihre Delta-Specs unter `openspec/changes/`. `openspec validate <change> --strict` prüft die Artefakte vor der Umsetzung. Der Merge- und Archivierungsschritt ist ein eigener Arbeitsschritt des Teams.

## Abweichungen und Abhängigkeiten

- AGENTS.md verwendet zweistellige IDs und enthält bereits UI und NF. README und OpenSpec-Konfiguration zeigen dreistellige IDs für andere Module. Für diesen Bereich wurden die vorgegebenen IDs aus AGENTS.md und Auftrag übernommen. Es gab keine kollidierende vorhandene Spec.
- Layout und Platzhalter schaffen die Integrationspunkte für A (Login, Profil), B (Inserate und Schema), C (Suchliste) und D (Nachrichten, Merkliste und Coverage-Verantwortung).
- Die Angular-Komponenten bauen auf dem Layout auf. Der API-Client verwendet die gemeinsame Toast-Komponente. Compose benötigt die Shell, CI benötigt Compose. Gestapelte Draft-PRs zielen bis zur Integration auf ihre direkten Basis-Branches und zeigen nur den jeweiligen Diff. Die Review-Reihenfolge folgt der Basis. Nach Merge der Basis den Folge-PR auf `main` umstellen und den Diff prüfen. Beim Squash-Merge der Basis für den Folge-PR gegebenenfalls einen neuen Branch mit dessen eigenen Commits erzeugen. Das vermeidet einen Force-Push.
- Der lokale System-Docker-Socket verweigerte Zugriff. Für die Compose-Prüfung richtete der Agent einen separaten Rootless-Daemon ein. Für die fehlenden ASP.NET-Pakete des lokalen SDKs verwendete der Agent ein isoliertes offizielles .NET SDK.
- Eine lokale npm-Installation schrieb eine beschädigte TypeScript-Datei. Der anschließende Lauf nutzte die aus demselben Lockfile erfolgreich installierten Abhängigkeiten des parallelen Worktrees.
- Die Seed-Vorlage enthält stabile Referenzen. Datenbankintegration, sichere Kontoerstellung und EF-Migrations folgen mit A und B. Die gemeinsame CI kann Service-Coverage auswerten, sobald Person D und die Feature-Verantwortlichen die Service-Tests liefern.
- Die Durchsetzung der Merge-Regeln erfordert die Owner-Freigabe und Aktivierung. Details stehen in `docs/ci.md`.

## Issue #7 am 3. Dezember 2026

- Wiederaufnahme im bestehenden Worktree `/tmp/kupido-ci-and-rules`. Sein Dateibaum fehlte, die Git-Metadaten und der Branch lagen im lokalen Repository. Der gesicherte Diff aus `a9e4abd` wurde auf `origin/main` bei `d91a3d078f222d3626627f13021d7c1a4636cd03` angewendet. Die Sicherungsbranches von #4, #5 und #7 bleiben erhalten.
- [PR #10](https://github.com/JakubDlc/Kupido/pull/10) und [PR #11](https://github.com/JakubDlc/Kupido/pull/11) sind gemergt. [PR #42](https://github.com/JakubDlc/Kupido/pull/42) brachte das weiterentwickelte Compose-Projekt auf `main`. Issue #7 kann direkt gegen `main` geprüft werden.
- `gh issue view 7 --comments` bestätigte die vorhandene OpenSpec-Referenz. `gh project item-edit` setzte das Issue im Kupido Project auf **In progress**. `gh issue view 7 --json projectItems` bestätigte die Änderung.
- Repository- und Issue-Dokumentation verlangen Issues mit REQ-IDs. Ein separater Kupido-Projektauftrag mit einer Vorgabe für GitHub-Issue-Templates war unter den verfügbaren Projektunterlagen nicht auffindbar. Die PR-Vorlage deckt Issue-Link, REQ-IDs, OpenSpec, Akzeptanzkriterien, Tests, Review und KI-Einsatz ab.
- Die erste lokale Browserprüfung zeigte einen veralteten Test für direkte Navigation zu geschützten Routen. Der überarbeitete Test prüft die Weiterleitung für Gäste und die vorhandenen Routen mit einer Test-Sitzung.
- Die CI-Architektur und die Owner-Schritte stehen in [docs/ci.md](ci.md). [Issue #15](https://github.com/JakubDlc/Kupido/issues/15) plant zusätzlich einen HTML-Bericht. #7 liefert TRX, die Cobertura-Rohdaten und die Coverage-Zusammenfassung im Backend-Job.

### Lokale Verifikation

| Befehl | Ergebnis |
| --- | --- |
| `npm ci` in `frontend/` mit Node 24.16.0 und npm 12.2.2 | Abhängigkeiten installiert. npm meldete Audit-Hinweise für bestehende Abhängigkeiten. |
| `npm run build` | Angular-Produktionsbuild erfolgreich. |
| `npm test -- --watch=false` | 7 Tests erfolgreich. |
| `npx playwright install chromium`, `npm run test:e2e` | Chromium bereitgestellt, nach Korrektur des Routentests 8 Tests erfolgreich. |
| `dotnet restore backend`, `dotnet build backend --no-restore -c Release` | .NET 10.0.404 erfolgreich, 0 Build-Warnungen und 0 Build-Fehler. Das vorinstallierte System-SDK 10.0.114 warf zuvor NETSDK1226. |
| `dotnet test backend --no-build -c Release --collect "XPlat Code Coverage" --results-directory "$result_dir" --logger trx` | 58 erfolgreich, 0 fehlgeschlagen, 0 übersprungen. Testcontainers nutzte einen separaten Rootless-Daemon. |
| `python3 -B scripts/service_coverage.py "$result_dir"` | 79 von 81 ausführbaren Service-Zeilen, 97,53 Prozent. Die Grenze von 70 Prozent ist erfüllt. |
| `python3 -B -m unittest discover -s scripts -p test_service_coverage.py` | 5 Tests erfolgreich, einschließlich Grenzwert, fehlender Messdaten und Zusammenführung über mehrere Berichte. |
| `actionlint .github/workflows/ci.yml`, `bash -n scripts/smoke-compose.sh` | Workflow-YAML und Shell-Syntax gültig. |
| `openspec validate 7-ci-and-rules --strict` | Change gültig. |
| `docker compose config --quiet`, `docker compose build`, `docker compose up -d --wait --wait-timeout 120` | Konfiguration gültig, beide Images gebaut, Frontend, Backend und PostgreSQL gesund. |
| `bash scripts/smoke-compose.sh` | Alle drei Smoke-Szenarien erfolgreich: App, API und SQL samt Volume; Aufruf von `/login`; HTTP 404 für unbekannten API-Pfad. |
| `docker compose down --volumes --remove-orphans` | Container, Netzwerk und Volume des Testprojekts `kupido-issue7-local` entfernt. |

Der System-Docker-Socket verweigerte Zugriff. Beim ersten Rootless-Versuch war der Ryuk-Socket falsch gemountet. Ein weiterer Versuch mit VFS erschöpfte den Platz auf `/tmp`. Die abschließenden Backend- und Compose-Prüfungen liefen mit korrigiertem Socket und Overlay-Speicher in einem neuen, isolierten Docker-Datenverzeichnis erfolgreich.

## Issue #4 am 9. Dezember 2026

Der erhaltene Git-Index des fehlenden Worktrees `/tmp/kupido-ui-components` entsprach dem Sicherungscommit `67115c2`. Der bestehende Branch wurde per Fast-forward auf `origin/main` bei `7ea6fff` aktualisiert und der gesicherte Diff erneut angewendet. Die Routenauflösung übernimmt Login, Registrierung und die Auth-Guards von `main` und ergänzt die Entwicklungsroute vor dem Fallback. Farb- und Layout-Tokens der vorhandenen Shell bilden die Basis für die Komponenten. Vor dem Commit wurde der Branch auf `bfd4096` aktualisiert. Der zwischenzeitliche Merge #53 betraf nur die zentrale Traceability.

| Prüfung | Lokaler Befund |
| --- | --- |
| `npm ci`, `npm run build` in `frontend/` | Abhängigkeiten installiert und Produktions-Build erstellt, Node 24.16.0 und npm 12.2.2. |
| `npm test -- --watch=false` | 10 Unit-Tests bestanden. |
| `npm run test:e2e` | 12 Chromium-Tests bestanden. Die vier neuen Fälle prüfen Tastaturbedienung bei 375 px und Darstellung bei 375, 768 und 1440 px. |
| `dotnet restore backend`, Release-Build und `dotnet test backend --no-build -c Release` | Build ohne Warnungen und Fehler, 61 Tests bestanden auf der abschließenden Basis. |
| `openspec validate 4-ui-components --strict` | Change gültig. |
| `docker compose config --quiet`, `docker compose build`, `docker compose up -d --wait --wait-timeout 120` und `bash scripts/smoke-compose.sh` | Beide Images gebaut, drei Dienste gesund. Frontend, API, PostgreSQL, Direktaufruf und API-404 geprüft. |
| Chromium-Aufruf von `http://127.0.0.1:18704/dev/ui` im Compose-Produktionsbuild | Die Überschrift „Seite nicht gefunden“ war sichtbar. Die Entwicklungsübersicht war nicht im DOM. |
| `docker compose down --volumes --remove-orphans` | Container, Netzwerk und Volume des isolierten Projekts `kupido-issue4-local` entfernt. |

Das [Design-System](design-system.md) beschreibt den Einsatz der Bausteine. [PR #54](https://github.com/JakubDlc/Kupido/pull/54) enthält den Implementierungscommit `085a3d9` und verlinkt den zugehörigen GitHub-Actions-Lauf nach der Prüfung.

## Issue #5 am 9. Dezember 2026

Der fehlende Dateibaum des bestehenden Worktrees `/tmp/kupido-api-client` wurde wiederhergestellt. Der Diff aus dem lokalen Sicherungscommit `2c306ed` wurde auf dem bestehenden Feature-Branch auf die Basis von #54 übertragen. Nach dem Merge von #54 wurde der Branch per Fast-forward auf `origin/main` bei `c788a9d` aktualisiert. Der anschließende Merge von #57 brachte die Verkäuferzuordnung nach `main`. Der bestehende Branch wurde erneut per Fast-forward auf `a764a4f` aktualisiert und Backend sowie Compose erneut geprüft.

Der Client verwendet den bestehenden JWT-Interceptor und die gemeinsame Toast-Komponente. Login und Registrierung übernehmen ihre Fehlermeldungen inline. Der erste Browsertest deckte auf, dass die asynchrone Fehlermeldung im zonenlosen Angular nicht aktualisiert wurde. Die Umstellung auf Signals wurde im anschließenden Lauf geprüft.

| Prüfung | Lokaler Befund |
| --- | --- |
| `npm ci`, `npm run build` | Abhängigkeiten installiert und Produktions-Build erstellt, Node 24.16.0 und npm 12.2.2. |
| `npm test -- --watch=false` | 24 Tests bestanden. |
| `npm run test:e2e` | 13 Chromium-Tests bestanden. |
| `dotnet restore backend`, Release-Build und `dotnet test backend --no-build -c Release` | Build ohne Warnungen und Fehler, 61 Tests bestanden auf der abschließenden Basis. |
| Angular-Dev-Proxy | `GET /api/health` lieferte `Healthy`. `POST /api/auth/login` mit leerem JSON lieferte HTTP 400 mit Validierungsdaten vom lokalen .NET-Backend. |
| `openspec validate 5-api-client --strict` | Change gültig. |
| `docker compose config -q`, `docker compose build`, `docker compose up -d --wait --wait-timeout 120`, `bash scripts/smoke-compose.sh` | Auf der abschließenden Basis sind beide Images gebaut und alle drei Dienste gesund. Der bestehende Smoke-Test und der zusätzliche Same-Origin-POST gegen `/api/auth/login` waren erfolgreich. |
| `docker compose down --volumes --remove-orphans` | Die beiden isolierten Compose-Testprojekte samt Netzwerken und Volumes aufgeräumt. |

Die Zuordnung für die Präsentation steht im [REST-Client-Leitfaden](api-client.md). [PR #58](https://github.com/JakubDlc/Kupido/pull/58) geht direkt gegen `main` und enthält den Implementierungscommit `f404dfe`. Die PR-Beschreibung hält den verifizierten CI-Lauf fest.

## 17.12.2026 · #102 · REQ-NF-04 und REQ-INS-05

42 Inserate geprüft und 42 Commons-Fotos für 35 Angebote eingebunden. Sieben Lücken stehen in [Demo-Daten](demo-data.md). Codex hat Recherche, Umsetzung, Tests und Sichtprüfung unterstützt. Angular-Build, 143 Unit-Tests, 19 Browser-Tests mit eigener Test-API, Release-Build, 211 Backend-Tests, 95,18 % Service-Zeilen, drei Vorlagentests und Compose-Smoke bestanden. Nach Backend-Neustart blieben die Zuordnungen stabil. Chromium prüfte alle Details bei 375 und 1440 Pixeln. OpenSpec validiert demo-product-photos strikt. Zwei ältere Changes scheitern in der Gesamtprüfung.
