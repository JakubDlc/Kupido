## Warum

CI und geschützter Hauptbranch für Kupido.

## Was ändert sich

Issue #7. Separate CI neben dem Copilot-Setup mit Branch-Protection-Anleitung. Aktivierung durch den Owner nach Freigabe.

## Anforderungen

REQ-NF-05, REQ-NF-03. Die Kürzel UI und NF stehen für Benutzeroberfläche und nichtfunktionale Projektanforderungen gemäß AGENTS.md.

## Außerhalb des Umfangs

Fachliche Features und Datenbankmodell.

## Capabilities

- `devops`

## Akzeptanzkriterien

- REQ-NF-05: Drei automatisierte Prüfungen für PRs gegen `main` und Pushes auf `main`, mit nachvollziehbaren Job-Ergebnissen.
- REQ-NF-05: Review-Vorlage und Beitragsregeln sind dokumentiert. Der Owner aktiviert und verifiziert den Schutz von `main` mit einem unabhängigen Review und den drei Pflichtchecks.
- REQ-NF-03: Backend-Tests erzeugen Coverage. Die Auswertung weist den gemessenen Anteil fachlicher Service-Zeilen aus und schlägt unter 70 Prozent oder bei fehlenden Messdaten fehl.
