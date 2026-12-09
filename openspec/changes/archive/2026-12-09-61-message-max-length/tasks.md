# Tasks

## 1. Maximallänge (REQ-MSG-01)

- [x] 1.1 Integrationstests mit `[Trait("Req", "REQ-MSG-01")]` in `Messaging/SendMessageTests.cs`: 2001 Zeichen → 400 ohne Speicherung auf beiden Endpunkten, genau 2000 Zeichen → auf beiden Endpunkten gespeichert. Prüfen: die 400-Tests laufen zuerst rot.
- [x] 1.2 `Message.MaxContentLength = 2000`, `[MaxLength]` an `SendMessageRequest.Content`, `HasMaxLength` in `KupidoDbContext`, Migration `AddMessageMaxLength` (`dotnet ef migrations add`). Prüfen: `dotnet test backend --filter "Req=REQ-MSG-01"` grün, `dotnet ef migrations has-pending-model-changes` meldet keine Änderungen.

## 2. Abschluss

- [x] 2.1 `dotnet build backend` und `dotnet test backend` grün; `docker compose up` (isoliert) wendet `AddMessageMaxLength` an und `scripts/smoke-compose.sh` ist grün.

## Workflow follow-up

- Change im selben PR archivieren.
- PR nach `main` mit „Closes #61“ und Verweis auf #21/#59.
