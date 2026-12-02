# Proposal

## Why

Issue #13 (AP 8.1a). Alle Teams brauchen eine gemeinsame Grundlage für Backend-Integrationstests, damit jede REQ-ID automatisiert nachgewiesen werden kann (REQ-NF-03). Ohne gemeinsame Testdatenbank und ohne einfachen Weg zu einem eingeloggten Benutzer baut sonst jedes Team eigene, inkompatible Lösungen.

## What Changes

- xUnit-Projekt `backend/Kupido.Tests` als gemeinsames Testprojekt. Bringt Issue #6 (PR #11) das Projekt schon auf `main`, wird es erweitert statt neu angelegt.
- Integrationstests laufen über `WebApplicationFactory` gegen die echte API.
- Jeder Testlauf nutzt eine eigene, wegwerfbare PostgreSQL-Testdatenbank (Testcontainers). Die Entwicklungsdatenbank bleibt unberührt.
- Test-User-Helper: Ein Test kann mit einem Aufruf einen HTTP-Client erhalten, der als bestimmter Test-Benutzer angemeldet ist, oder einen anonymen Client.
- Kurze Anleitung `docs/testing.md` für alle Teams.

Betroffene REQ-IDs: REQ-NF-03 (neu, Teil „Testinfrastruktur“). Der CI-Teil von REQ-NF-03 folgt in AP 8.1b.

## Capabilities

### New Capabilities
- `test-infrastructure`: Gemeinsame Infrastruktur für automatisierte Backend-Tests (Testdatenbank, Test-Benutzer, Nachverfolgbarkeit über REQ-IDs).

### Modified Capabilities

## Impact

- Neue Test-Abhängigkeiten: `Testcontainers.PostgreSql`, `Respawn`, `Microsoft.AspNetCore.Mvc.Testing`.
- Lokale Testläufe und CI brauchen Docker.
- `Program.cs` muss für Tests erreichbar sein (`public partial class Program`), falls noch nicht vorhanden.
- Abhängigkeiten: Backend-Grundgerüst aus Issue #6, Authentifizierung aus Issue #12 (AP 3.1). Der Helper funktioniert auch, solange #12 noch nicht gemerged ist.

## Außerhalb des Scopes

- Coverage-Bericht und CI-Integration (AP 8.1b).
- Fachliche Tests anderer Module; die schreiben die jeweiligen Teams.
- Frontend-Tests.
