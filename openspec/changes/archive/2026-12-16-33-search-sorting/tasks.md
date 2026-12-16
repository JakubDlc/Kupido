# Tasks

## 1. Sortierverhalten testen

- [x] 1.1 PostgreSQL-Integrationstests mit `[Trait("Req", "REQ-SRCH-06")]` für Standard `newest`, beide Preisrichtungen, Gleichstände, ungültige Werte und Sortierung mit Filtern/Paging ergänzen; gezielter Testlauf muss Reihenfolge, Statuscode und Seiteninhalte prüfen.

## 2. Sortierung implementieren

- [x] 2.1 Optionalen Queryparameter `sort` mit den spezifizierten Tokens und HTTP-400-Validierung unbekannter Werte durch Request und Service führen; die Validierungstests aus 1.1 müssen bestehen.
- [x] 2.2 Sortierzweige im Repository nach Filterung und vor Paging anwenden und für Gleichstände deterministische Kriterien verwenden; die Sortier-Integrationstests aus 1.1 müssen bestehen.

## 3. Integration

- [x] 3.1 `docker compose up -d` in einer isolierten Compose-Umgebung ausführen und Backend- sowie Frontend-Tests starten; Compose muss healthy sein und alle Tests müssen grün laufen.
