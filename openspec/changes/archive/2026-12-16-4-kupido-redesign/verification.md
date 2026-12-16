# Kupido – Redesign, 10.12.2026

## Umfang (REQ-UI-01)

- Design-Tokens: Violett #7C3AED, Hover #6D28D9, Hell #F8F9FC, Dunkel #111827 / #1F2937. Inter lokal mit OFL-Lizenz. Kartenradius 16 px, Buttonradius 10 px.
- Header: obere Navigation, primäre Erstellaktion, zugänglicher Theme-Wähler (System/Hell/Dunkel, lokal gespeichert). Systempräferenz wird mit CSS live übernommen.
- Feed/Suche: Suchleiste, Seitenfilter, einklappbare Mobilfilter, 3/2/1 Karten pro Zeile, Trefferzahl, Sortierung, Pagination und vorhandene Lade-/Fehler-/Leerzustände.
- Detail: große Galerie, Preis- und Metadatenblock, Beschreibung, Angaben und Verkäufer. Mobil einspaltig.
- Erstellung: übersichtliche Formularabschnitte, Bilder-URL-Felder, Veröffentlichungsaktion und bestehende Fehleranzeigen.
- API, Auth-Service/Guard/Interceptor, Listing-Service, Suchservice und Backend-Code sind unverändert.

## Prüfergebnisse

| Prüfung | Ergebnis |
|---|---|
| Angular Produktionsbuild | erfolgreich, Initialbundle ca. 313 KB |
| Angular Unit Tests | 48/48 |
| Playwright Chromium | 15/15, inklusive 375–1920 CSS-Pixel, Theme und Mobillayout |
| .NET Build | erfolgreich, 0 Warnungen / 0 Fehler |
| .NET Tests | 175/175 |

Die Frontend-Tests mit Daten nutzen simulierte API-Antworten. Beim Browserlauf war die echte API auf Port 5000 nicht gestartet; ein vollständiger End-to-End-Test mit laufender Datenbank und Live-Login bleibt offen. Node v25 ist außerhalb der im Projekt angegebenen LTS-Engine-Versionen; die Befehle liefen trotzdem erfolgreich.

## Git / Workflow

Lokaler Branch `feature/4-kupido-redesign`; bestehende geschlossene Issue #4 (REQ-UI-01) als Referenz. OpenSpec-Änderung unter diesem Verzeichnis. Kein Commit/Push/PR angelegt. Vor Beginn bereits vorhandene Änderungen an package.json und package-lock.json wurden nicht verändert. Für die reguläre Teamfreigabe sind eine neue passende Issue und ein Review/PR erforderlich.

## Abgleich mit main – 10.12.2026

Main-Stand: 17f3edf (Merge PR #82, Nachrichten-UI).
Konflikte in Home und Inserat-Detail zusammengeführt; Merken-Button und Kontaktformular
übernommen. Favoriten, Posteingang und Konversation nutzen die bestehenden Design-Tokens,
Oberflächen und das responsive Layout. Keine Änderung an Services oder Geschäftslogik.

- Angular-Produktionsbuild: erfolgreich.
- Angular-Unit-Tests: 110/110.
- .NET-Build: 0 Fehler / 0 Warnungen; Backend-Tests: 175/175.
- Playwright: 17/17 mit separater temporärer PostgreSQL-Testdatenbank.
- Neuer Live-Integrationstest mit zwei Konten: Inserat merken, Merkliste öffnen,
  Verkäufer kontaktieren, Konversation und Posteingang im Dark Mode bei 375 px.
- Die separate Testdatenbank wurde nach dem Test beendet; der bestehende Docker-Stack blieb unverändert.

## CI-Nachbesserung – PR #84

- Main (ff11fe6, #83) mit Fokusbeibehaltung bei busy-Buttons übernommen; Theme-Farben und Busy-Hover-Schutz kombiniert.
- Browser-Integration wartet auf die erfolgreiche PUT-Antwort (204), bevor die Merkliste neu geladen wird. Die optimistische UI-Aktualisierung allein genügt nicht als Persistenznachweis.
- Lokal: Produktionsbuild und .NET-Build erfolgreich, 117 Frontend-Unit-Tests, 175 Backend-Tests, 17 Browser-Tests sowie drei zusätzliche Wiederholungen des Integrationstests erfolgreich.
