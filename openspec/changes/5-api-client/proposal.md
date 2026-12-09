## Warum

Verständliche API-Fehler für Kupido.

## Was ändert sich

Issue #5. Ein injizierbarer relativer API-Pfad, HttpClient und ein Fehler-Interceptor für Clientanfragen. Login und Registrierung nutzen den gemeinsamen Transport. Token- und Sessionlogik bleiben im Auth-Feature.

## Anforderungen

REQ-UI-02, REQ-NF-01. Die Kürzel UI und NF stehen für Benutzeroberfläche und nichtfunktionale Projektanforderungen gemäß AGENTS.md.

## Außerhalb des Umfangs

Fachliche Features und Datenbankmodell.

## Capabilities

- `ui`

## Akzeptanzkriterien

- GET, POST, PUT, PATCH und DELETE verwenden eine konfigurierbare relative Basis. Query-Parameter, JSON und FormData sind getestet.
- Fehler werden verständlich auf Deutsch gemeldet. Globale Fehler verwenden `UiToast` aus Issue #4. Formulare können dieselben Fehler inline anzeigen.
- Login und Registrierung verwenden den gemeinsamen Transport. Der vorhandene JWT-Interceptor bleibt für Token zuständig.
- `/api` ist über Entwicklungsproxy und Compose erreichbar.
