# Proposal

## Why

Kupido benötigt eine verlässliche Identitäts- und Sitzungsverwaltung, damit Benutzerkonten angelegt, geschützt genutzt und für spätere geschützte Funktionen wiedererkannt werden können. Das Arbeitspaket AP 3.1 schafft die Grundlage für Inserate, Favoriten und Nachrichten, die nur authentifizierten Benutzern zugänglich sein dürfen.

Die Anfrage bezeichnet das Produkt als „Bazar“ und verwendet zweistellige Kurzformen wie `REQ-AUTH-01`. Im Repository ist das Produkt als Kupido dokumentiert und `openspec/config.yaml` schreibt dreistellige, stabile IDs vor. Dieses Proposal verwendet daher die kanonischen IDs `REQ-AUTH-001`, `REQ-AUTH-002` und `REQ-NF-002`; sie entsprechen den angefragten Anforderungen `REQ-AUTH-01`, `REQ-AUTH-02` und `REQ-NF-02`.

## What Changes

- Einführung der Fähigkeit `user-auth` für Registrierung, Login, Logout und JWT-basierte Zugriffskontrolle.
- Bereitstellung von REST-Endpunkten für Registrierung und Login; Logout löscht den lokal gespeicherten Token im Frontend.
- Speicherung von Benutzern mit eindeutigem E-Mail-Schlüssel und ausschließlich BCrypt-gehashten Passwörtern.
- Validierung von E-Mail-Adresse und Mindestpasswortlänge sowie verständliche Fehlerantworten für ungültige Eingaben und nicht authentifizierte Zugriffe.
- Ausgabe eines JWT nur bei gültigen Zugangsdaten und Ablehnung fehlender, ungültiger oder abgelaufener JWTs an geschützten Endpunkten.
- Angular-Registrierungs- und Loginseiten, Auth-Service, Route-Guard und HTTP-Interceptor unter Verwendung der bestehenden UI- und API-Konventionen.
- Automatisierte Backend- und Frontend-Tests mit vollständiger REQ-Traceability; die Service-Schicht wird mit mindestens 70 % abgedeckt.
- Die EF-Core-Datenbankänderung wird als Migration geplant und muss mit PostgreSQL sowie `docker compose up` lauffähig bleiben.

Außerhalb des Scopes liegen Passwort-Reset, E-Mail-Verifikation, Rollen- und Adminverwaltung, Refresh Tokens, serverseitige Token-Revocation/Blacklist, Social Login, Zwei-Faktor-Authentifizierung, Profilbearbeitung sowie Bezahlung und Versand.

## Capabilities

### New Capabilities

- `user-auth`: Benutzerregistrierung, Anmeldung, Abmeldung und Absicherung von API- und Frontend-Routen mit JWT.

### Modified Capabilities

- Keine. Unter `openspec/specs/` existieren derzeit keine bestehenden Capability-Specs.

## Impact

- **Issue/Traceability:** Die Issue-Nummer wurde in der Anfrage nicht angegeben und bleibt als offene Voraussetzung für Branch und PR zu ergänzen. Betroffene REQ-IDs: neu `REQ-AUTH-001`, `REQ-AUTH-002`, `REQ-NF-002`; keine geänderten oder entfernten IDs.
- **Backend:** neue Auth-Controller-, Service-, Repository-, DTO-, Entity- und JWT-Konfiguration innerhalb der vorhandenen Schichten; geschützte Endpunkte verwenden die ASP.NET-Core-Authentifizierung.
- **Datenbank:** Benutzer-Entity mit eindeutigem E-Mail-Index und BCrypt-Hash; EF-Core-Migration für PostgreSQL. Die genaue Einordnung in das von AP 2.4 festgelegte Datenmodell ist vor Umsetzung abzustimmen.
- **Frontend:** neue Auth-Feature-Seiten und Auth-Infrastruktur für Tokenverwaltung, Route-Schutz, API-Header und Fehlermeldungen.
- **Abhängigkeiten:** AP 2.2 (Projektgerüst & Docker, Person E) und AP 2.4 (Datenmodell & Architektur, Person B). Architekturentscheidungen dieser Arbeitspakete werden nicht eigenständig geändert; fehlende Schnittstellen und Konfigurationswerte werden in `design.md` als offene Entscheidungen dokumentiert.
- **Betrieb/Sicherheit:** JWT-Schlüssel und weitere Geheimnisse kommen ausschließlich aus sicherer Konfiguration bzw. Umgebungsvariablen und werden weder in das Repository eingecheckt noch über API-Responses ausgegeben.
