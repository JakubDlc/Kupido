# Tasks

## 1. Kombinierte Filter testen

- [x] 1.1 PostgreSQL-Integrationstests mit `[Trait("Req", "REQ-SRCH-08")]` für alle Filter gemeinsam, nicht passende Kriterien, Teilmengen und Paging ergänzen; gezielter Testlauf muss Treffer, Counts und Seiteninhalte prüfen.

## 2. Gemeinsame Filterung absichern

- [x] 2.1 Suchabfrage prüfen und notwendige Korrekturen vornehmen, damit alle gesetzten Filter vor Count und Paging als UND-Bedingungen wirken; alle REQ-SRCH-08-Tests müssen bestehen.

## 3. Integration

- [ ] 3.1 `docker compose up -d` in einer isolierten Compose-Umgebung ausführen und Backend- sowie Frontend-Tests starten; Compose muss healthy sein und alle Tests müssen grün laufen.
