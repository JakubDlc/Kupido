# Design

## Kontext

Die Playwright-Konfiguration startet mit `webServer` nur `npm start` auf `127.0.0.1:4201`; der Dev-Server leitet `/api` laut `proxy.conf.json` an `http://127.0.0.1:5000` weiter. Die bestehenden Tests (`shell.spec.ts`, `api-client.spec.ts`, `ui-components.spec.ts`) kommen ohne Backend aus. Die API migriert beim Start automatisch, sofern ein `ConnectionStrings__DefaultConnection` gesetzt ist, und benötigt für Login einen `Jwt__Key`. Der Frontend-Job der CI führt `npm run test:e2e` bisher ohne API und Datenbank aus.

## Ziele / Nicht-Ziele

**Ziele:**

- Der Weg Formular → `POST /api/listings` → Detailseite wird im echten Browser gegen eine echte API und Datenbank geprüft.
- Der Test schlägt fehl, wenn nach dem Absenden nicht auf die Detailseite navigiert wird.
- Der Test läuft lokal und im bestehenden CI-Job `Frontend build and tests` grün.

**Nicht-Ziele:**

- Test der Login- oder Registrierungsoberfläche.
- Mocking der API.
- Änderungen an Formular, Routing, API oder Datenmodell.

## Entscheidungen

### Echter Server statt Mock

Der Test verwendet kein `page.route`-Mocking. Nur mit laufender API wird bewiesen, dass Formular, Proxy, Authentifizierung, Persistenz und Detailseite zusammenspielen. Deshalb startet die CI für die Browser-Tests PostgreSQL und die API.

### Anmeldung über die API

Registrierung (`POST /api/auth/register`) und Login (`POST /api/auth/login`) laufen über den `request`-Kontext von Playwright gegen denselben Proxy wie die App. Das Token wird per `addInitScript` in `localStorage` unter `kupido.auth.token` gesetzt, bevor die App startet. Die Login-Oberfläche ist nicht Teil dieses Issues; der Test prüft gezielt den Anlege-Ablauf.

### Bild-URL ohne absichtlichen Netzwerkfehler

Das Formular verlangt eine `http(s)`-URL. Statt einer nicht erreichbaren Adresse nutzt der Test `${location.origin}/favicon.svg`. So bleibt die Console-Prüfung aussagekräftig und die Detailseite lädt ein echtes Bild.

### Stabile Assertions

- Eindeutige E-Mail pro Lauf (`e2e-listing-<Zeitstempel>-<Zufall>@example.invalid`).
- `toHaveURL` auf das UUID-Muster von `/listings/{id}` belegt die Weiterleitung.
- Erfolgsmeldung, Überschrift, Preis, Ort, Zustand und Beschreibung werden auf der Detailseite geprüft.
- Gegenprobe über `GET /api/listings/{id}`: Das Inserat ist persistiert und enthält Titel und Preis.
- Gesammelte `pageerror`- und Console-Error-Einträge müssen leer sein.

### CI

Der Frontend-Job erhält einen PostgreSQL-Service auf Port 5432. Im selben Schritt wie `npm run test:e2e` wird die API mit `dotnet run` auf Port 5000 gestartet, auf `/api/health` gewartet und nach dem Testlauf per `trap` beendet. Ein eigener Schritt wäre riskanter, weil ein dort gestarteter Hintergrundprozess den Schritt nicht zwingend überlebt.

## Risiken / Trade-offs

- [Längere Laufzeit] → Der Frontend-Job installiert zusätzlich das .NET SDK und startet Postgres; dafür prüft er den Ablauf wirklich Ende-zu-Ende.
- [Feste Ports] → 5000 für die API und 4201 für das Frontend sind bereits durch Proxy und Playwright-Konfiguration vorgegeben.
- [Testdaten] → Lokal sammeln sich Testbenutzer und -inserate in der Entwicklungsdatenbank; die CI-Datenbank ist flüchtig. Aufräumen wäre ein eigener Schritt.
- [Abhängigkeit von der API] → Der Test kann nicht isoliert nur mit dem Frontend laufen; er gehört deshalb in den Job, der die API startet.
