## Anlass

Issue #6 setzt REQ-NF-04 um. Ein frisch geklontes Repository soll mit Docker allein eine lokal erreichbare Entwicklungs- und Demo-Umgebung starten können.

## Änderungen

- Compose startet Angular, eine technische ASP.NET Core Web API und PostgreSQL mit Gesundheitsprüfungen und persistentem Datenbankvolume.
- Der Frontend-Webserver liefert Angular-Routen aus und leitet relative API-Pfade ins interne Netzwerk weiter.
- Ein Smoke-Test prüft die statische Oberfläche, den API-Pfad, die Dienstbereitschaft und das Volume.

## Capabilities

### New Capabilities

- `devops`: Reproduzierbarer Start und Betrieb der lokalen Anwendung. Das Modul erfasst nichtfunktionale Betriebsanforderungen.

### Modified Capabilities

## Auswirkungen

`docker-compose.yml`, Build-Dateien, technische .NET-Anwendung, Tests und Startanleitung. Die Angular-Basis kommt aus Issue #3. Fachliche API-Endpunkte, EF-Core-Modell, Migrationen und Demo-Seeding liegen in separaten Issues.
