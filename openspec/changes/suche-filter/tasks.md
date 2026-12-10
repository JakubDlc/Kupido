# Tasks

## 1. Suche und Paging

- [x] 1.1 PostgreSQL-Integrationstests mit `[Trait("Req", "REQ-SEARCH-001")]` für Treffer in Titel und Beschreibung ohne Beachtung der Groß-/Kleinschreibung, Paging-Standardwerte, angegebene Parameter, Antwortfelder, Standardreihenfolge und ungültige Paging-Werte ergänzen; die Tests müssen die Spec-Fälle abdecken.
- [x] 1.2 `GET /api/listings` im bestehenden Listings-Endpunkt implementieren: `page=1`, `pageSize=20`, Seitengröße 1–50, HTTP 400 bei ungültigen Werten sowie paginierte Suchtreffer; die REQ-SEARCH-001-Tests müssen grün laufen.
- [x] 1.3 Mit PostgreSQL-Integrationstests mehrere Seiten und die Reihenfolge bei gleichen Erstellungszeitpunkten prüfen; Filter, Count und Paging müssen serverseitig ausgeführt werden, ohne alle Inserate vorab zu materialisieren.

## 2. Integration

- [x] 2.1 `docker compose up` ausführen und anschließend alle Backend- und Frontend-Tests ausführen; Compose muss starten und alle Tests müssen grün sein.
