## Kontext

`main` enthält das OpenSpec- und Copilot-Setup. Die technische API entsteht für Compose. Die Angular-Basis wird separat in Issue #3 entwickelt.

## Ziele

Ein reproduzierbarer Start mit drei Containern, ein persistentes PostgreSQL-Volume und eine gemeinsame Browser-URL für die Webanwendung und API.

## Entscheidungen

- Compose startet PostgreSQL, wartet auf eine Bereitschaftsprüfung des finalen TCP-Listeners und startet dann das Backend. Der Frontend-Webserver wartet auf den HTTP-Healthcheck des Backends.
- NGINX liefert die Produktionsdateien aus und verwendet für Angular-Routen einen Fallback auf `index.html`. Der Pfad `/api/` wird mit unverändertem URI an `backend:8080` weitergeleitet.
- Nur das Frontend wird an einem Host-Port veröffentlicht. Standardmäßig ist dies `127.0.0.1:8080`. `KUPIDO_PORT` ist optional konfigurierbar.
- Die technische API liefert `GET /api/health`. Sie nutzt das ASP.NET-Core-Framework und hat keine fachlichen Endpunkte oder Datenbankabhängigkeiten. Die Datenbankverbindung ist für die spätere EF-Core-Integration als `ConnectionStrings__DefaultConnection` vorbereitet.
- `npm ci` nutzt den Angular-Lockfile. Die Angular- und .NET-Builds laufen in getrennten Build-Stufen. PostgreSQL 17 verwendet ein benanntes Volume unter `/var/lib/postgresql/data`.
- Demo-Konfiguration wird über `.env.example` dokumentiert. EF-Core-Entitäten, Seed-Importe und Migrationen sind eigenständige Arbeitspakete.

## Risiken

Der fachliche Datenbankzugriff lässt sich erst mit dem späteren Datenmodell testen. Der Smoke-Test prüft daher PostgreSQL direkt, die technische API über den Proxy und einen Angular-Deep-Link.
