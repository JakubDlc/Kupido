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

### Pull Request und Abnahme

- Implementierung: [`6e311f5`](https://github.com/JakubDlc/Kupido/commit/6e311f5a5baf6e785a19543294069569d6b8ca00). Der bestehende Branch wurde ohne Force-Push aktualisiert.
- [PR #51](https://github.com/JakubDlc/Kupido/pull/51) zielt auf `main`. GitHub führt #7 als verknüpftes Issue. Der Projektstatus **In review** wurde nach dem Öffnen des PRs gesetzt und über `gh issue view 7 --json projectItems` überprüft.
- [GitHub-Actions-Lauf 47123384620](https://github.com/JakubDlc/Kupido/actions/runs/47123384620) für `6e311f5`: **Frontend build and tests**, **Backend build and tests** und **Compose smoke test** erfolgreich. `gh run download 47123384620 --name backend-test-results` bestätigte das TRX- und Cobertura-Artefakt. Die erneute Auswertung des Artefakts ergab 79 von 81 Zeilen, 97,53 Prozent.
- Beim ersten Lauf warnte GitHub vor dem Node-20-Runtime-Ziel der verwendeten Actions. Der Folgecommit stellte die fünf Actions des neuen Workflows auf Major-Versionen mit Node-24-Runtime um.
- Nail-bsc mergte #51 als [`d2105f7`](https://github.com/JakubDlc/Kupido/commit/d2105f70c1e8691ec127578585573acde6ed6133). GitHub führt kein Review für #51. Die API meldete nach dem Merge weiterhin `protected: false` und keine effektiven Branch-Regeln.
- [Push-Lauf 47123695270 auf main](https://github.com/JakubDlc/Kupido/actions/runs/47123695270): alle drei Checks erfolgreich. Damit sind beide automatischen Auslöser belegt.
- GitHub schloss #7 beim Merge und verschob es in **Done**. Wegen der offenen Protection-Abnahme wurde der Projektstatus auf **In review** zurückgestellt und per API überprüft.
- [`bc6672c`](https://github.com/JakubDlc/Kupido/commit/bc6672c7b55c747679e0838a479b7b42753b60b1) mit der Actions-Aktualisierung und den Nachweisen wurde erst nach dem Merge gepusht. Er liegt mit dieser Abschlussdokumentation auf `feature/7-ci-and-rules`. Die geänderte YAML besteht `actionlint`. Die aktualisierten Actions-Versionen haben auf diesem Commit keinen GitHub-Lauf ausgelöst, da #51 bereits gemergt war.
- Offen bleiben Owner-Freigabe, Einrichtung und Verifikation des Rulesets, ein unabhängiges Review des Stands sowie die OpenSpec-Archivierung nach abgeschlossener Abnahme.
