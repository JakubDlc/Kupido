## Kontext

Die Angular-Shell stellt Gestaltungstokens in `frontend/src/styles.css` bereit. Die aktuelle Basis enthält bereits die Anmelde- und Registrierungsseiten, Zugriffsschutz für fachliche Routen und den Compose-Stack.

## Entscheidung

- Gemeinsame Standalone-Komponenten und Direktiven bauen auf den vorhandenen Tokens auf. Native Buttons, Formularfelder und der native modale Dialog behalten Standardverhalten für Fokus, Tastatur und Formulare.
- Die Inseratkarte setzt sich aus der allgemeinen Karte, Bild, Preis und Badge zusammen. Features übergeben ihre Daten und behandeln Ereignisse für Toast und Pagination.
- Angular ersetzt die leere Routendatei nur im Entwicklungs-Build. Die Übersicht unter `/dev/ui` wird dann als Lazy Route geladen. Die Anmeldung und die geschützten Routen behalten ihre vorhandenen Einträge.
- Playwright prüft die Komponenten bei 375, 768 und 1440 CSS-Pixeln. Ein Browseraufruf des Produktionscontainers prüft die Fallback-Route. Unit-Tests prüfen native Semantik, Bildfehler und Pagination bei einer leeren Ergebnisliste.
