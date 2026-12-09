# Tasks

## 1. Kategorie-Filter-Tests

- [x] 1.1 PostgreSQL-Integrationstests mit `[Trait("Req", "REQ-SRCH-02")]` für exakten case-insensitive Kategorienfilter, Kombination mit Textsuche, leeren Filter und gefiltertes Paging ergänzen; gezielter Testlauf muss die erwarteten Ergebnisse und Counts prüfen.

## 2. Kategorie-Filter implementieren

- [x] 2.1 Optionalen `category`-Parameter durch Request, Service und Repository führen; den Filter serverseitig und vor Count/Paging anwenden; die Tests aus 1.1 müssen grün laufen.

## 3. Integration

- [x] 3.1 `docker compose up -d` in einer isolierten Compose-Umgebung ausführen und Backend- sowie Frontend-Tests starten; Compose muss starten und alle Tests müssen grün sein.
