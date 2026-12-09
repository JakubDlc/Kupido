# Proposal

## Warum

AP 3.2 ergänzt die bereits vorhandene Authentifizierung um die erste nutzbare Benutzeroberfläche nach der Anmeldung: Benutzer sollen ihr eigenes Profil pflegen und ihre eigenen Inserate gesammelt sehen können. Das Proposal bezieht sich auf die angefragten Anforderungen `REQ-USR-01` und `REQ-USR-02` und ist Person A zugeordnet. Eine GitHub-Issue-Nummer war zum Zeitpunkt der Erstellung nicht bekannt.

Der Produktname ist im Repository `Kupido`; die Anfrage verwendet zusätzlich den Namen „Bazar“. Die Artefakte folgen daher den Repository-Konventionen und verwenden `Kupido`.

## Änderungen

- Neue geschützte Profil-API zum Anzeigen und Bearbeiten des aktuell angemeldeten Benutzers mit den Feldern Name, Ort und Telefon.
- Identitätsermittlung ausschließlich aus dem bestehenden JWT; es gibt keinen frei wählbaren Benutzerbezeichner in der Update-Route.
- Neue geschützte API für die seitenweise Liste der Inserate des angemeldeten Benutzers.
- Angular-Profilseite mit Reactive Form sowie Ansicht „Meine Inserate“ mit dem vorhandenen `authGuard`, API-Services und verständlichem Leerzustand.
- Backend- und Angular-Tests mit vollständiger Zuordnung zu `REQ-USR-01` bzw. `REQ-USR-02`.

Betroffene REQ-IDs: `REQ-USR-01` und `REQ-USR-02` (neu in dieser Change).

## Capabilities

### New Capabilities

- `user`: Eigenes Profil anzeigen/bearbeiten und eigene Inserate anzeigen.

### Modified Capabilities

- `user-auth`: Die bestehende JWT-Identität und der vorhandene geschützte Benutzerzugriff werden als Grundlage verwendet; Authentifizierung selbst wird nicht neu implementiert.
- `listings`: Die Inseratdaten werden um einen persistenten Besitzerbezug und eine serverseitig gefilterte „Meine Inserate“-Abfrage erweitert, sobald AP 4.1 diese Schnittstelle liefert.

## Abhängigkeiten und fehlende Voraussetzungen

- AP 3.1 ist im geprüften Stand vorhanden: `User`/JWT, `[Authorize]`, `ClaimsPrincipalExtensions.TryGetUserId`, `GET /api/auth/me`, Angular `AuthService`, Interceptor und `authGuard`.
- AP 4.1 ist im geprüften Stand noch nicht vollständig vorhanden. `Listing` enthält aktuell keinen `SellerId`, `ListingsController` bietet nur `POST /api/listings`, und `IListingRepository`/`IListingService` besitzen keine Listenabfrage.
- Vor `apply` muss AP 4.1 entweder den Besitzerbezug und die passende Listen-Schnittstelle bereitstellen oder die Schnittstelle in diesem Issue ausdrücklich freigeben. Dieses Proposal plant keine Änderung an fremden Features außerhalb dieses fachlichen Zusammenhangs.
- Die EF-Core-Migration für Profilfelder und den Listing-Besitzer muss mit der bestehenden `Users`-/`Listings`-Migration abgestimmt werden.

## Auswirkungen

- **Backend:** neue Profil-DTOs, Profil-Service/-Repository-Erweiterung und Controller; Erweiterung des Listing-Repositorys/-Services um `GetMineAsync` und Paging; keine Entities als API-Response.
- **Datenbank:** Profilfelder auf `User`; `SellerId` als erforderlicher Fremdschlüssel auf `Listing`, sofern AP 4.1 diesen noch nicht eingeführt hat; EF-Core-Migration erforderlich.
- **Angular:** neuer Feature-Ordner `frontend/src/app/features/profile/`, Ersetzung der geschützten Platzhalter für `/profile` und `/my-listings`, Wiederverwendung des bestehenden HTTP-Interceptors und `authGuard`.
- **Docker/Compose:** keine neuen Services, Ports oder Umgebungsvariablen vorgesehen; Migration muss beim bestehenden API-Start ausgeführt werden.
- **Issue/Branch/PR:** nach Erstellung der Issue sind Nummer, Branch nach `feature/<issue-number>-implement-user-profile` und PR-Referenz (`Closes #<issue>`) in den Artefakten/PR zu ergänzen.

## Außerhalb des Scopes

- Profile anderer Benutzer anzeigen oder bearbeiten.
- E-Mail-Adresse, Passwort, Passwort-Reset, Rollen, Adminfunktionen oder Avatarverwaltung ändern.
- Inserate erstellen, bearbeiten, löschen, suchen, sortieren oder detailliert anzeigen.
- Favoriten, Nachrichten, Bezahlung, Versand und mobile App.
- Serverseitige Token-Revocation; die Authentifizierung bleibt die Verantwortung von AP 3.1.

## Offene Fragen

- **Feldvalidierung:** Welche Maximal­längen und Pflicht-/Optionalregeln gelten für Name, Ort und Telefon? Bis zur Entscheidung sind konservative DataAnnotations und trim-basierte Eingabevalidierung nur als Planungsannahme zu behandeln.
- **Fehlerantworten:** Soll ein fehlender Benutzer aus einem gültigen JWT `404 ProblemDetails` liefern oder als inkonsistente Identität `401`? Die allgemeine Konvention legt `401` für nicht authentifiziert und `404` für nicht gefunden nahe; der konkrete Profilfall muss bestätigt werden.
- **Verkaufte Inserate:** Sollen als verkauft markierte Inserate in „Meine Inserate“ erscheinen? Der aktuelle Listing-Stand definiert keinen Verkaufsstatus.
- **API-Routen:** Sind `GET/PUT /api/users/me` und `GET /api/listings/mine` mit dem AP-4.1-Vertrag vereinbar, oder existiert dort bereits eine andere Route?
- **ID-Konvention:** Die Anfrage verwendet `REQ-USR-01/02`, während `openspec/config.yaml` `USER` und dreistellige IDs vorgibt. Vor `apply` muss das Team bestätigen, ob die angefragten stabilen IDs beibehalten oder auf kanonische IDs abgebildet werden.

