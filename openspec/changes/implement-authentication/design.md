# Design

## Context

Der Projektstand enthält das Angular-Frontend aus AP 2.2 sowie ASP.NET-Core-, PostgreSQL- und Compose-Grundgerüst aus AP 2.2/AP 2.4. Die Angular-Shell verwendet Standalone Components, lazy geladene Feature-Routen und relative `/api/`-Pfade. Das Backend nutzt `backend/Kupido.Api`, `KupidoDbContext` als EF-Core-Kontext und `docker-compose.yml` mit dem Dienstnamen `db`. Die Verhaltensverträge stehen in `specs/user-auth/spec.md`; dieses Dokument beschreibt die technische Richtung.

## Goals / Non-Goals

**Goals:**

- Eine schichtenkonforme Authentifizierung für ASP.NET Core und Angular definieren.
- Passwörter mit BCrypt hashen und JWTs sicher erzeugen sowie validieren.
- Eine migrationstaugliche Benutzerpersistenz für PostgreSQL vorsehen.
- Frontend-Routen, API-Aufrufe und Logout-Verhalten zentral absichern.
- Fehler-, Sicherheits- und Testgrenzen so festlegen, dass jedes Szenario aus der Spec nachvollziehbar umgesetzt werden kann.

**Non-Goals:**

- Keine serverseitige Token-Widerrufsliste: Logout beendet die lokale Frontend-Sitzung, die JWT-Gültigkeit bleibt bis zum Ablauf bestehen.
- Keine Refresh-Token-Architektur, Passwort-Wiederherstellung, E-Mail-Verifikation, Rollen oder Zwei-Faktor-Authentifizierung.
- Keine Änderung fremder Datenmodell- oder Architekturentscheidungen aus AP 2.4 ohne Abstimmung.

## Decisions

### REST-Schnittstelle

- `POST /api/auth/register` nimmt ein Request-DTO mit E-Mail-Adresse und Passwort an und liefert bei Erfolg HTTP 201 ohne geheime Felder.
- `POST /api/auth/login` nimmt ein Request-DTO mit E-Mail-Adresse und Passwort an und liefert bei Erfolg HTTP 200 mit einem Response-DTO, das den JWT enthält.
- Ein Backend-Logout-Endpunkt ist nicht erforderlich. Der Angular-Auth-Service löscht beim Logout den Token und setzt den lokalen Authentifizierungszustand zurück.
- Validierungsfehler werden als `ProblemDetails` mit HTTP 400 ausgegeben; unbekannte E-Mail und falsches Passwort werden einheitlich mit HTTP 401 beantwortet, damit keine Benutzeraufzählung entsteht.

Alternative: Unterschiedliche Fehler für unbekannte E-Mail und falsches Passwort wären für Debugging bequemer, würden aber die Existenz registrierter Konten offenlegen.

### Backend-Schichten

- Ein `AuthController` delegiert vollständig an einen `IAuthenticationService`; Persistenzzugriff erfolgt über ein Repository beziehungsweise die im AP-2.4-Datenmodell vorgesehene Abstraktion.
- Das Request-/Response-DTO-Modell verhindert, dass EF-Core-Entities nach außen gelangen oder Passwortfelder serialisiert werden.
- Der Authentifizierungsservice normalisiert die E-Mail-Adresse nach der bestehenden Teamkonvention, prüft Eindeutigkeit und Validierung, verwendet BCrypt für Hash und Verify und erstellt bei erfolgreichem Login einen signierten JWT.
- ASP.NET-Core-JWT-Bearer-Authentifizierung prüft Signatur, Aussteller/Audience sofern konfiguriert sowie Ablaufzeit. Geschützte Endpunkte verwenden `[Authorize]` beziehungsweise die etablierte Policy-Konfiguration.

Alternative: Authentifizierungslogik im Controller würde weniger Dateien erzeugen, verletzt aber die vorhandene Controller-Service-Repository-Schichtung und erschwert Service-Tests.

### EF Core und PostgreSQL

- Die bestehende beziehungsweise in AP 2.4 definierte Benutzer-Entity erhält mindestens eine persistierte Benutzer-ID, normalisierte eindeutige E-Mail-Adresse und BCrypt-Passwort-Hash; das Klartextpasswort ist kein Entity-Feld.
- Der eindeutige Index auf der normalisierten E-Mail-Adresse wird durch eine EF-Core-Migration angelegt. Der Service behandelt zusätzlich die mögliche Unique-Constraint-Verletzung race-safe als Validierungsfehler.
- Die Migration wird nur über EF-Core-Migrations eingebracht; kein manuelles SQL und keine direkte DbContext-Nutzung im Controller.

Alternative: E-Mail-Eindeutigkeit nur im Service zu prüfen wäre nicht ausreichend, weil parallele Registrierungen eine Duplikation erzeugen könnten.

### JWT-Konfiguration und Geheimnisse

- Der JWT-Schlüssel wird aus einer nicht eingecheckten Konfiguration beziehungsweise Docker-Umgebungsvariable gelesen. Entwicklungswerte dürfen nur über lokale, ignorierte Konfiguration bereitgestellt werden.
- Konfiguration validiert beim Start, dass ein ausreichend langer Schlüssel vorhanden ist. Der Schlüssel, BCrypt-Hash und Passwort werden nie in DTOs, Logs oder Fehlermeldungen aufgenommen.
- Claims bleiben auf die für die nachgelagerten Anforderungen nötige Benutzeridentität beschränkt; Rollenclaims werden nicht eingeführt.

### Angular-Integration

- `AuthService` kapselt Register-, Login- und Logout-Aufrufe sowie den reaktiven Authentifizierungszustand. Die Tokenablage verwendet die im Team festgelegte Browser-Speicher-Konvention; falls diese noch nicht existiert, wird sie vor Umsetzung mit AP 2.2 abgestimmt.
- Ein HTTP-Interceptor fügt den Bearer-Header nur bei vorhandenem Token hinzu und lässt Auth-Endpunkte ohne Token unverändert.
- Ein `AuthGuard` schützt Routen, die Authentifizierung verlangen, und leitet nicht authentifizierte Benutzer auf die Loginseite weiter.
- Registrierungs- und Loginseiten sind Standalone Components im Auth-Feature und verwenden vorhandene UI-Bausteine. Clientseitige Formvalidierung ergänzt, aber ersetzt nicht die Backendvalidierung. API-`ProblemDetails` werden in verständliche Meldungen übersetzt.

### API- und Testabdeckung

- Service-Unit-Tests verwenden xUnit und tragen `[Trait("Req", "REQ-...")]`; Integrations-/Controller-Tests prüfen HTTP-Status, DTOs, Datenbankpersistenz und JWT-Middleware.
- Angular-Tests nennen die REQ-ID im Testtitel und prüfen Formulare, Interceptor, Guard und Logout. Ein Abdeckungsreport weist mindestens 70 % für die Auth-Service-Schicht aus.

## Betroffene API-Endpunkte und Datenbankobjekte

| Bereich | Vertrag |
|---|---|
| Registrierung | `POST /api/auth/register` |
| Login | `POST /api/auth/login` |
| Geschützte Ressourcen | Bestehende oder für Tests definierte Endpunkte mit Bearer-JWT und `[Authorize]`; keine neue fachliche Ressource in diesem Change |
| EF-Core-Entity | Bestehende/abzustimmende `User`-Entity aus AP 2.4 mit eindeutiger E-Mail und BCrypt-Hash |
| Migration | Neue EF-Core-Migration für Benutzerfelder und eindeutigen E-Mail-Index, falls AP 2.4 diese noch nicht enthält |

## Risiken / Trade-offs

- **[Risiko]** Der Projektcode und die von AP 2.4 gelieferte Entity existieren beim Erstellen dieses Plans noch nicht. → Vor Implementierung Schnittstellen, Namespace, User-Entity und bestehende API-Konventionen gegen AP 2.2/AP 2.4 prüfen; keine parallele Architektur neu erfinden.
- **[Risiko]** Ein statischer JWT bleibt bis zum Ablauf gültig, wenn nur lokal ausgeloggt wird. → Kurze, abgestimmte Access-Token-Laufzeit konfigurieren und die Einschränkung explizit dokumentieren; serverseitige Revocation ist außerhalb des Scopes.
- **[Risiko]** Ein ungeeigneter oder geloggter Schlüssel kompromittiert alle Tokens. → Geheimnisse ausschließlich über sichere Laufzeitkonfiguration, Startvalidierung und Tests auf fehlende Offenlegung behandeln.
- **[Risiko]** Browser-Speicherung in `localStorage` ist bei XSS auslesbar. → Vor Umsetzung die Teamkonvention abstimmen; Interceptor und Logout so kapseln, dass ein späterer Wechsel zu einer sichereren Ablage die API des Auth-Service nicht ändert.

## Migration Plan

1. Voraussetzungen und Schnittstellen aus AP 2.2 sowie AP 2.4 prüfen und die Auth-Konfiguration in Backend und Docker-Compose ergänzen.
2. EF-Core-Migration erzeugen und gegen PostgreSQL anwenden; vorhandene Benutzerbestände sind bei einem leeren MVP-Datenbestand nicht zu migrieren.
3. Backend deployen, danach Angular-Auth-Feature aktivieren und geschützte Routen/Interceptor verbinden.
4. Rollback: Frontend-Auth-Routen deaktivieren und Backend auf den vorherigen Commit zurücksetzen. Die neue Migration nur zurückrollen, wenn keine abhängigen Benutzer-/Fremdschlüssel-Daten vorhanden sind; andernfalls eine kontrollierte Vorwärtsmigration verwenden.

## Auswirkungen auf docker-compose

Es werden keine neuen Services oder Ports benötigt. Die bestehende Backend-Konfiguration muss eine Laufzeitvariable beziehungsweise Secret-Quelle für den JWT-Schlüssel sowie die vereinbarten JWT-Parameter erhalten. Der Schlüssel darf nicht als Klartext in `docker-compose.yml`, im Repository oder in API-Antworten stehen.

## Abgestimmter Projektstand aus AP 2.2 und AP 2.4

- Backend-Projekt: `backend/Kupido.Api`, Testprojekt: `backend/Kupido.Tests`, Solution: `backend/Kupido.slnx`.
- Datenbank: PostgreSQL über `ConnectionStrings__DefaultConnection`; der Auth-Change verwendet `KupidoDbContext` und die Migration `InitialCreate`.
- Frontend: Auth-Komponenten liegen unter `frontend/src/app/features/auth/`; API-Aufrufe verwenden relative `/api/auth/...`-Routen.
- Tokenablage: Browser-`localStorage` unter dem gekapselten Schlüssel `kupido.auth.token`; ein späterer Wechsel kann über `AuthService` erfolgen.
- Docker: keine neuen Services oder Ports; `JWT_KEY` wird ausschließlich als Laufzeitvariable an das Backend weitergereicht.

## Open Questions

- Welche konkrete Issue-Nummer gehört zu AP 3.1 und muss in Branch/PR ergänzt werden?
