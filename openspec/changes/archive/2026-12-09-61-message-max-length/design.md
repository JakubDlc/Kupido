# Design

## Context

Siehe proposal.md. Auf `main` (PR #59): `SendMessageRequest.Content` mit `[Required]`, `Messages.Content` als `text NOT NULL` aus Migration `AddMessaging`. Beide Endpunkte `POST /api/listings/{listingId}/messages` und `POST /api/conversations/{conversationId}/messages` nutzen denselben Request.

## Goals / Non-Goals

**Goals:** Grenze an einer Stelle definieren und in API und Datenbank gleich durchsetzen.

**Non-Goals:** Grenze im Frontend (AP 6.1c).

## Decisions

### Eine Konstante an der Entität

`Message.MaxContentLength = 2000`, verwendet von `[MaxLength(Message.MaxContentLength)]` am Request und `HasMaxLength(...)` in `KupidoDbContext`. An der Entität statt am DTO, damit `Data` nicht von `Dtos` abhängt.

### Validierung per DataAnnotation

`[MaxLength]` greift in der Modellvalidierung von `[ApiController]` und liefert 400 als `ValidationProblemDetails`, bevor der Service läuft; damit wird auch nichts gespeichert. Gezählt wird der Text vor dem Trimmen.

### Neue Migration statt `AddMessaging` ändern

`AddMessaging` ist schon auf `main` und kann lokal angewendet sein; eine nachträgliche Änderung würde dort nicht mehr ausgeführt. Neue Migration `AddMessageMaxLength`: `ALTER COLUMN "Content" TYPE character varying(2000)`.

## Risks / Trade-offs

- [Bestehende Nachrichten über 2000 Zeichen] → Die Migration schlägt fehl (PostgreSQL kürzt nicht). Sehr unwahrscheinlich, weil der Endpunkt erst seit PR #59 existiert und kein Frontend ihn nutzt; Abhilfe: betroffene Nachrichten kürzen oder löschen.
