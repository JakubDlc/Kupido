# Tasks

## 1. Ortsfilter-Tests

- [x] 1.1 PostgreSQL-Integrationstests mit `[Trait("Req", "REQ-SRCH-04")]` für vollständige/teilweise Ortsangabe ohne Beachtung der Groß-/Kleinschreibung, leeren Wert und Kombination mit Filtern/Paging ergänzen; gezielter Testlauf muss Treffer und Counts prüfen.

## 2. Ortsfilter implementieren

- [x] 2.1 Optionalen `location`-Wert durch Request, Service und Repository führen und serverseitig vor Count/Paging anwenden; die Tests aus 1.1 müssen grün laufen.

## 3. Integration

- [x] 3.1 `docker compose up -d` in einer isolierten Compose-Umgebung ausführen und Backend- sowie Frontend-Tests starten; Compose muss healthy sein und alle Tests müssen grün laufen.
