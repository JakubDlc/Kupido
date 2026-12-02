## Kontext

Zum Startpunkt liegen weder EF-Core-Entities noch ein Authentifizierungsmodell vor.

## Entscheidungen

- Eine separate JSON-Datei dokumentiert das Beispielmaterial. Node verwendet für den Vorlagentest ausschließlich Standardbibliotheken.
- Stabile Schlüssel werden beim späteren Import als Abgleichschlüssel verwendet. Der Preis ist in Eurocent gespeichert.
- Reservierte E-Mail-Adressen unter `example.invalid` kennzeichnen fiktive Konten. Alle Konten erhalten erst im späteren Import Zugangsdaten nach Teamkonvention.
- Ein optionales Bildfeld bleibt bis zur Einbindung lokaler, für die Demo freigegebener Dateien leer. Die Anwendung kann für diese Daten einen Bild-Platzhalter darstellen.

## Schnittstellen

API-Routen, EF-Core-Entitäten, Migrationen und Docker Compose bleiben unverändert. Die spätere Integration benötigt die Fachmodelle von Person B und Kontoerstellung von Person A.
