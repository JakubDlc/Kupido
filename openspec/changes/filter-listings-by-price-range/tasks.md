# Tasks

## 1. Preisfilter-Tests

- [x] 1.1 PostgreSQL-Integrationstests mit `[Trait("Req", "REQ-SRCH-03")]` für inklusive Bereichsgrenzen, einzelne Grenzen, keinen Filter sowie Preisfilter mit weiteren Kriterien und Paging ergänzen; gezielter Testlauf muss Treffer, Counts und Seiten prüfen.

## 2. Preisfilter implementieren

- [x] 2.1 Optionale `minPrice`-/`maxPrice`-Werte durch Request, Service und Repository führen und serverseitig vor Count/Paging anwenden; die Tests aus 1.1 müssen grün laufen.

## 3. Integration

- [ ] 3.1 `docker compose up -d` in einer isolierten Compose-Umgebung ausführen und Backend- sowie Frontend-Tests starten; Compose muss healthy sein und alle Tests müssen grün laufen.
