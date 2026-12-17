## Context
#90 importiert stabile IDs, #96 verwaltet lokale Bilder.
## Goals / Non-Goals
Offline-Betrieb ohne Änderung des API-Vertrags oder der Produkttexte.
## Decisions
Der Seeder übernimmt lokale Dateien über IImageStorage. Schlüssel und Verkäufer begrenzen die Zuordnung. Bestehende eigene Bilder bleiben erhalten. Compose bindet die Quellen schreibgeschützt ein.
## Risks / Trade-offs
Unbelegte Produktdetails bleiben als solche dokumentiert. Bei fehlendem Lizenznachweis bleibt das Inserat bildlos.
