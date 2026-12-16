# Tasks

## 1. Voraussetzungen und Testgerüst

- [x] 1.1 Schnittstellen aus AP 2.2 und AP 2.4 (User-Entity, Repository-/DbContext-Konvention, API-Basis-URL, Tokenablage, Docker-Konfiguration) abgleichen und in `design.md` dokumentieren.
- [x] 1.2 BCrypt-/JWT-Abhängigkeiten und sichere Konfigurationsschlüssel festlegen; Build und Test für fehlenden JWT-Schlüssel prüfen.
- [x] 1.3 Backend-Testgerüst mit xUnit und REQ-Traits aufsetzen; fokussierter Testlauf ist ausführbar.
- [x] 1.4 Angular-Auth-Testgerüst für Standalone Components, AuthService, Guard und Interceptor einrichten; Angular-Testlauf ist erfolgreich.

## 2. Registrierung (REQ-AUTH-001)

- [x] 2.1 Tests für gültige Registrierung, doppelte E-Mail, zu kurzes Passwort und BCrypt-Hash-Speicherung mit `[Trait("Req", "REQ-AUTH-001")]` anlegen und ausführen.
- [x] 2.2 DTOs, Benutzerpersistenz mit eindeutiger E-Mail und EF-Core-Migration `InitialCreate` für PostgreSQL implementieren.
- [x] 2.3 `IAuthenticationService` und `POST /api/auth/register` über Controller → Service → Repository implementieren; Validierungsfehler liefern `ProblemDetails`.
- [x] 2.4 Registrierungs- und Service-Coverage messen; der Auth-Service erreicht mindestens 70 % Zeilenabdeckung.

## 3. Login, JWT und Sicherheit (REQ-AUTH-002, REQ-NF-002)

- [x] 3.1 Tests für erfolgreichen Login, falsches Passwort, unbekannte E-Mail und JWT-Schutz mit passenden REQ-Traits anlegen.
- [x] 3.2 BCrypt-Verifikation, JWT-Erzeugung und JWT-Bearer-Konfiguration mit Ablaufprüfung implementieren; fehlender Schlüssel wird kontrolliert abgelehnt.
- [x] 3.3 `POST /api/auth/login` mit einheitlichem HTTP-401-Verhalten und sicheren DTO-Responses implementieren.
- [x] 3.4 Geschützten Endpunkt `GET /api/auth/me` mit `[Authorize]` absichern; gültige, fehlende, ungültige und abgelaufene JWTs testen.
- [x] 3.5 Angular-Tests für Login/Logout, Interceptor und Guard mit REQ-IDs anlegen.
- [x] 3.6 AuthService, Loginseite, Registrierungsseite, Logout-Funktion, Interceptor und Auth-Guard als Angular-Feature implementieren.
- [x] 3.7 Backend-Coverage auswerten und die geforderte Service-Abdeckung dokumentieren; `AuthenticationService` erreicht 100 % Zeilenabdeckung.

## 4. Integration und Übergabe

- [x] 4.1 API-Verträge, JWT-Umgebungsvariablen, Migration und lokale Startvoraussetzungen dokumentieren; keine Secrets eintragen.
- [x] 4.2 `docker compose up -d --build --wait --wait-timeout 120` mit EF-Core-Migration und vollständigem Stacklauf geprüft; Datenbank, Backend und Frontend wurden erfolgreich als `Healthy` bestätigt.

## Workflow follow-up

- Issue #12 und die Branch-Konvention `feature/12-implement-authentication` verwenden.
- Nach erfolgreicher Compose-Prüfung committen, pushen und einen PR mit `Closes #12`, REQ-IDs und Abschnitt „KI-Einsatz“ erstellen.
- Nach Merge den Change mit dem vorgesehenen OpenSpec-Archivierungsworkflow archivieren.
