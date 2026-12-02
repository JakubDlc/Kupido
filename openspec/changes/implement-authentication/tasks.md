# Tasks

## 1. Voraussetzungen und Testgerüst

- [ ] 1.1 Schnittstellen aus AP 2.2 und AP 2.4 (User-Entity, Repository-/DbContext-Konvention, API-Basis-URL, Tokenablage, Docker-Konfiguration) mit Person E und Person B abgleichen und als konkrete Projektentscheidungen dokumentieren; verifizieren durch aktualisierte Design-Notizen ohne Änderung fremder Architekturentscheidungen.
- [ ] 1.2 BCrypt- und JWT-Abhängigkeiten sowie sichere Konfigurationsschlüssel im bestehenden Backend-/Docker-Setup festlegen; verifizieren durch erfolgreichen Dependency-Installations-/Build-Schritt und einen Test, der bei fehlendem JWT-Schlüssel kontrolliert fehlschlägt.
- [ ] 1.3 Backend-Testgerüst für den Authentifizierungsservice und API-Tests mit xUnit aufsetzen; verifizieren durch einen ausführbaren Testlauf mit mindestens einem `[Trait("Req", "REQ-AUTH-001")]`-Test.
- [x] 1.4 Angular-Auth-Testgerüst für Standalone Components, AuthService, Guard und Interceptor einrichten; verifizieren durch einen erfolgreichen fokussierten Angular-Testlauf.

## 2. Registrierung (REQ-AUTH-001)

- [ ] 2.1 Tests zuerst: gültige Registrierung, doppelte E-Mail, Passwort unter acht Zeichen und BCrypt-Hash-Speicherung als xUnit-Tests mit `[Trait("Req", "REQ-AUTH-001")]` anlegen; verifizieren durch erwartete HTTP-/Persistenzassertions und zunächst rot ausgeführte Tests.
- [ ] 2.2 Request-/Response-DTOs, Benutzerpersistenz mit eindeutiger E-Mail und EF-Core-Migration für PostgreSQL implementieren; verifizieren durch grüne Registrierungs- und Migrationstests sowie einen Test, der Passwort und Hash nicht in Responses findet.
- [ ] 2.3 Authentifizierungsservice und `POST /api/auth/register` über Controller → Service → Repository implementieren; verifizieren durch grüne Service- und API-Tests für alle REQ-AUTH-001-Szenarien und `ProblemDetails` bei HTTP 400.
- [ ] 2.4 Service- und API-Testabdeckung für die Registrierung messen und die Auth-Service-Schicht auf mindestens 70 % bringen; verifizieren durch den Coverage-Report.

## 3. Login, JWT und Sicherheit (REQ-AUTH-002, REQ-NF-002)

- [ ] 3.1 Tests zuerst: erfolgreichen Login, falsches Passwort, unbekannte E-Mail, gültigen JWT, fehlenden JWT sowie ungültigen/abgelaufenen JWT als xUnit-Tests mit passenden `[Trait("Req", "REQ-AUTH-002")]` bzw. `[Trait("Req", "REQ-NF-002")]` anlegen; verifizieren durch Status-, Token- und Schutzassertions und zunächst rot ausgeführte Tests.
- [ ] 3.2 BCrypt-Verifikation, JWT-Erzeugung und sichere JWT-Bearer-Konfiguration einschließlich Ablaufprüfung implementieren; verifizieren durch grüne Login-, Token- und Middleware-Tests sowie den Nachweis, dass geheime Konfiguration und Passwortdaten nicht in Responses/Logs erscheinen.
- [ ] 3.3 `POST /api/auth/login` mit einheitlichem HTTP-401-Verhalten für unbekannte E-Mail und falsches Passwort implementieren; verifizieren durch grüne Controller-/Integrations-Tests und DTO-Serialisierungstests ohne Passwortfelder.
- [ ] 3.4 Einen vorhandenen oder für die Integration definierten geschützten API-Endpunkt mit `[Authorize]` beziehungsweise der vereinbarten Policy absichern; verifizieren durch HTTP-Tests mit gültigem, fehlendem, ungültigem und abgelaufenem JWT.
- [x] 3.5 Angular-Tests zuerst: REQ-AUTH-002-Tests für Login/Logout und REQ-NF-002-Tests für Interceptor und Guard anlegen; verifizieren durch Testtitel mit den REQ-IDs, die den Token-Header, Weiterleitung und Tokenlöschung prüfen.
- [x] 3.6 AuthService, Loginseite, Logout-Funktion, HTTP-Interceptor und Auth-Guard als Standalone-Angular-Feature implementieren; verifizieren durch grüne Angular-Tests, verständliche Darstellung der API-`ProblemDetails` und einen Nachweis, dass nach Logout kein Bearer-Header mehr angehängt wird.
- [ ] 3.7 Backend- und Frontend-Coverage auswerten, fehlende Szenarien ergänzen und mindestens 70 % Service-Schicht-Abdeckung sicherstellen; verifizieren durch reproduzierbaren Coverage-Befehl und dokumentierten Report.

## 4. Integration und Übergabe

- [ ] 4.1 API-Verträge, benötigte Umgebungsvariablen und lokale Startvoraussetzungen dokumentieren, ohne Secrets einzutragen; verifizieren durch Review der Dokumentation und Suche nach versehentlich enthaltenen JWT-Schlüsseln, Passwörtern oder `.env`-Dateien.
- [ ] 4.2 Letzte Integration prüfen: `docker compose up` erfolgreich starten, EF-Core-Migration anwenden und Backend- sowie Frontend-Tests vollständig grün ausführen; verifizieren durch die vollständigen Build-/Testausgaben und einen manuellen Registrierungs-, Login- und Logout-Durchlauf.

## Workflow follow-up

- Issue-Nummer ergänzen und den vorgeschriebenen Branch `feature/<issue>-implement-authentication` verwenden.
- Nach Umsetzung Review durch eine zweite Person und PR mit `Closes #<issue>`, den REQ-IDs und dem Abschnitt „KI-Einsatz“ erstellen.
- Nach Merge den Change mit dem vorgesehenen OpenSpec-Archivierungsworkflow archivieren.
