## Kontext

Auf main enthält Kupido bisher OpenSpec und GitHub-Copilot-Einrichtung. Die Shell stellt eine gemeinsame Angular-Standalone-Komponente bereit.

## Entscheidungen

- Route-Konfiguration bündelt die Integrationspunkte. Bereiche im Aufbau verwenden einen gemeinsam geladenen Platzhalter mit Routendaten. Der Wildcard-Eintrag behandelt unbekannte URLs.
- Auth stellt zukünftig ein Signal über einen Angular-Injection-Token bereit. Der voreingestellte Zustand ist Gast.
- Die mobile Navigation ist eine Disclosure mit einem nativen Button, `aria-expanded`, Escape-Behandlung und Fokuswiederherstellung.
- Zentral definierte CSS-Variablen bilden die Grundlage für Issue #4. Navigation und Seitenrahmen passen sich mit flexiblen Abständen und einem 60-rem-Breakpoint an.
- Browser-Tests prüfen die Layoutgrenzen und die Bedienung in Chromium.

## Schnittstellen

Der Change führt keine API-Endpunkte und keine EF-Core-Entitäten oder Migrationen ein. Angular erzeugt die statischen Dateien unter `frontend/dist/kupido/browser`. Im Entwicklungsmodus verwendet die Shell Port 4200. Die gemeinsame API- und Compose-Anbindung erfolgt in Issues #5 und #6.
