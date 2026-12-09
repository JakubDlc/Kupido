# Tasks

## 1. Paging-Verhalten testen

- [ ] 1.1 PostgreSQL-Integrationstests mit `[Trait("Req", "REQ-SRCH-07")]` für Standardwerte, angeforderte Seiten, Seitenmetadaten, ungültige Parameter und Paging mit kombinierten Filtern ergänzen; gezielter Testlauf muss Status, Counts und Seiteninhalte prüfen.

## 2. Paging-Vertrag absichern

- [ ] 2.1 Suchendpunkt gegen den Paging-Vertrag prüfen und notwendige Korrekturen an Validierung, Count oder Seitenberechnung vornehmen; alle REQ-SRCH-07-Tests müssen bestehen.

## 3. Integration

- [ ] 3.1 `docker compose up -d` in einer isolierten Compose-Umgebung ausführen und Backend- sowie Frontend-Tests starten; Compose muss healthy sein und alle Tests müssen grün laufen.
