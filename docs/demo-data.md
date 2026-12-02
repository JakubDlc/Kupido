# Demo-Daten für Kupido

Issue #8 · REQ-NF-04 · OpenSpec `8-demo-data`

Die versionierte [Vorlage](../demo/kupido-demo.json) enthält zehn fiktive Konten, sieben Kategorien und 42 Inserate in sieben österreichischen Orten. Preise sind in Eurocent gespeichert. `0` steht für ein kostenloses Angebot. Zustände reichen von `like-new` bis `fair`. Das Bildfeld ist leer. Für die spätere Präsentation kann das Frontend den gemeinsamen Bild-Platzhalter verwenden oder das Team eigene, freigegebene lokale Fotos zuordnen.

## Lokal prüfen

Vom Repository-Stamm aus ausführen:

```bash
node --test demo/kupido-demo.test.mjs
openspec validate 8-demo-data --strict
```

Der erste Test prüft Anzahl, Orte, Zustände, Preisformat und die Verwendung aller Konten und Kategorien. Der zweite Test prüft eindeutige Schlüssel, Referenzen und den Aufbau der fiktiven Konten. Zum Zeitpunkt des Tests fehlte die Vorlage zunächst erwartungsgemäß (`ENOENT`). Nach ihrer Erstellung bestanden beide Tests.

## Integration nach Fertigstellung der Fachmodelle

Die endgültige Datenbankintegration ist offen. Dieser Stand stellt die Vorlage und ihre Tests bereit. Die Vorlage enthält keine Zugangsdaten, API-Antworten oder Produktionsdaten.

1. Person B ordnet die Kategorien, Verkäufer, Artikelzustände, Preise und Bilder den tatsächlichen Entities zu. Schemaänderungen laufen über EF-Core-Migrationen.
2. Person A legt den Weg zur Kontoerstellung und zum Passwort-Hashing fest. Falls für die Präsentation ein Login gebraucht wird, kommt ein Demo-Passwort über die lokale Konfiguration.
3. Der Import wird nur in der Entwicklungs- oder Demo-Umgebung und nach bewusster Aktivierung ausgeführt. Er nutzt die stabilen `key`-Werte zum Wiedererkennen und speichert über die vorgesehene EF-Core-Seeding-Schnittstelle. Für Beziehungen werden die separat aufgelösten Schlüssel verwendet.
4. Integrationstests prüfen einen Import bei leerer Datenbank, zwei aufeinanderfolgende Importe mit unveränderten Zeilenzahlen und einen übersprungenen Import in Production.
5. Die Frontend-Demo bezieht ihre Inserate nach der Fachintegration über die vorhandenen REST-Endpunkte. Bis dahin kann die JSON-Vorlage bei der Präsentation zusammen mit den Vorlagentests gezeigt werden.

Docker Compose ist Bestandteil von Issue #6. In diesem unabhängigen Branch gibt es daher keinen Compose-Start zu verifizieren.
