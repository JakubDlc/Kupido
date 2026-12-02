# Proposal

## Warum

Issue #38 setzt REQ-INS-01 um. Ohne das Anlegen von Inseraten gibt es im Marktplatz keinen Inhalt: Suche, Detailseite, Favoriten und Nachrichten setzen alle auf gespeicherten Inseraten auf. Auf `main` existiert bisher nur das technische API-Gerüst (Health-Endpunkt), weder Fachmodell noch Datenbankzugriff.

## Änderungen

- Neuer API-Endpunkt `POST /api/listings` legt ein Inserat an und antwortet mit 201 und dem gespeicherten Inserat.
- Titel, Beschreibung, Preis, Kategorie, Ort und Zustand sind Pflichtfelder; fehlt eines, antwortet die API mit 400 als ProblemDetails und speichert nichts.
- Bis zu 5 Bilder (URLs) können mitgegeben werden; mehr als 5 werden mit 400 abgelehnt.
- Erstes EF-Core-Modell (`Listing`), `KupidoDbContext` und Migration `CreateListings` als Grundlage für die weiteren Inserate-Anforderungen.

Betroffene REQ-IDs: REQ-INS-01 (neu).

## Capabilities

### New Capabilities

- `listings`: Anlegen von Inseraten durch Benutzer.

### Modified Capabilities

## Auswirkungen

- `backend/Kupido.Api/`: neue Ordner `Entities`, `Data`, `Dtos`, `Repositories`, `Services`, `Controllers` sowie Migration; `Program.cs` registriert DbContext, Repository und Service.
- `backend/Kupido.Tests/`: neue Tests mit Trait `Req=REQ-INS-01`.
- `docker-compose.yml` bleibt unverändert; Migrationen werden beim Start der API angewendet.

## Außerhalb des Scopes

- Authentifizierung/Verkäuferzuordnung (#12): Das Inserat hat in diesem Change noch keinen Besitzer; REQ-INS-02 und REQ-INS-03 bauen darauf auf.
- Angular-Formular zum Anlegen (REST-Client #5, Login #12).
- Suche, Detailseite (#41), Favoriten, Nachrichten.
- Bild-Upload mit Dateispeicher: Bilder werden als URLs entgegengenommen.
