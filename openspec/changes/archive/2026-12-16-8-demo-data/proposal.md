## Warum

Für die Entwicklungs- und Präsentationsumgebung braucht Kupido einen wiederholbar prüfbaren österreichischen Beispieldatensatz. Issue #8 ergänzt den Demo-Kontext von REQ-NF-04. Die Anforderungen an den Start der Umgebung liegen in Issue #6.

## Änderungen

Eine versionierte JSON-Vorlage umfasst fiktive Konten, Kategorien und Inserate. Ein automatisierter Test validiert Umfang, Schlüssel und Referenzen. Die Anleitung beschreibt die spätere Einbindung.

## Capabilities

### New Capabilities

- `demo-fixtures`: Reproduzierbare Datenvorlage für die Entwicklungs- und Demo-Umgebung (REQ-NF-04, Teilaspekt).

## Auswirkungen

Neue Dateien unter `demo/` und `docs/`. Datenbankintegration, Zugangsdaten, APIs und fachliche Entities liegen außerhalb dieses Changes. Die Vorlage kann nach Festlegung der Modelle durch Person A und B übernommen werden.
