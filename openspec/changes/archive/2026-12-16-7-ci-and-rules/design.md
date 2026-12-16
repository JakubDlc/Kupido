## Kontext

`main` enthält Angular und Compose aus PR #10 und #11 sowie eine .NET-10-API und xUnit-Tests. Die Tests verwenden für PostgreSQL-Integrationstests bereits Testcontainers und für die Messung den Coverlet-Collector.

## Entscheidungen

- Ein Workflow mit drei stabilen Job-Namen deckt Frontend, Backend und Compose ab. Angular nutzt sein Lockfile, den Node-Patchstand aus dem Dockerfile und das vorhandene Playwright-Projekt.
- Backend-Tests laufen einmal einschließlich Coverage-Collector. Die CI zeigt die Service-Zeilenabdeckung in der Job-Zusammenfassung und stellt Cobertura und TRX zum Download bereit. Der Coverage-Change #15 bleibt eigenständig. Seine geplante Darstellung als HTML-Bericht ist ein eigener Abnahmepunkt.
- Die Messung betrachtet Implementierungsdateien in `backend/Kupido.Api/Services/`. Interfaces haben keine ausführbaren Zeilen. `JwtTokenService.cs` ist technische Token-Infrastruktur und liegt außerhalb der fachlichen Messung. Zeilen aus mehreren Klassen oder Berichten werden pro Datei und Zeilennummer zusammengeführt.
- Der Compose-Job verwendet einen eigenen Projektnamen für Netzwerk, Container und Volume. Das vorhandene Smoke-Skript prüft Service-Health, Nginx, die API und eine PostgreSQL-Abfrage. Der Job entfernt die Ressourcen auch bei Prüfungsfehlern.
- Der Owner aktiviert das Ruleset nach dem ersten erfolgreichen CI-Lauf und vor dem Merge von #7. Die Kontrolle der effektiven Einstellungen ist ein eigener Abnahmeschritt.

## Integration

Basis ist der aktuelle `main`. Beide Infrastrukturabhängigkeiten sind bereits enthalten. Der PR für #7 geht direkt gegen `main`.
