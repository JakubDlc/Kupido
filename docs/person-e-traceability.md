# Traceability · Person E

Status und Testbelege beziehen sich auf die einzelnen Branches. Die Team-Matrix von Person D kann diese Zuordnung übernehmen.

| REQ-ID | Issue | Change und Delta-Spec | Szenario | Testdatei und Testname | PR | Status |
| --- | --- | --- | --- | --- | --- | --- |
| REQ-UI-01 | #3 | `3-frontend-shell/specs/responsive-shell/spec.md` | Navigation auf sechs Bildschirmbreiten | `frontend/e2e/shell.spec.ts` · responsive shell is usable at ${width}px | [#10](https://github.com/JakubDlc/Kupido/pull/10) | Chromium an sechs Breiten geprüft |
| REQ-UI-01 | #3 | ebenda | Mobile Navigation mit Tastatur | `frontend/e2e/shell.spec.ts` · mobile menu supports keyboard navigation and Escape | [#10](https://github.com/JakubDlc/Kupido/pull/10) | Lokal geprüft |
| REQ-UI-01 | #3 | ebenda | Authentifizierter Navigationszustand | `frontend/src/app/layout/header/header.spec.ts` · updates guest navigation when Auth reports a signed-in user | [#10](https://github.com/JakubDlc/Kupido/pull/10) | Lokal geprüft |
| REQ-UI-01 | #3 | ebenda | Routen für fachliche Module und unbekannte URLs | `frontend/e2e/shell.spec.ts` · feature routes and fallback resolve on direct navigation | [#10](https://github.com/JakubDlc/Kupido/pull/10) | Lokal geprüft |
| REQ-UI-01 | #4 | `4-ui-components/specs/ui/spec.md` | Aktionen, Formulare und Dialoge per Tastatur | `frontend/e2e/ui-components.spec.ts` bei 375 px und `frontend/src/app/shared/ui.spec.ts` | [#54](https://github.com/JakubDlc/Kupido/pull/54) | Tastatur, native Semantik und Fokus lokal geprüft |
| REQ-UI-01 | #4 | ebenda | Karten, Rückmeldungen und Seitennavigation | Browserfälle für 375, 768 und 1440 px, Unit-Tests für Bildfehler und null Seiten | ebenda | Lokal geprüft |
| REQ-UI-01 | #4 | ebenda | Entwicklungsübersicht | Browser-Tests auf `/dev/ui` und zusätzlicher Chromium-Aufruf gegen den Compose-Produktionsbuild | ebenda | Ergebnisse im Arbeitsprotokoll |
| REQ-NF-01 | #5 | `5-api-client/specs/ui/spec.md` | Anfragen mit Query und Nutzdaten | `frontend/src/app/core/api.spec.ts`, HTTP-Prüfungen über Dev-Proxy und Compose | [#58](https://github.com/JakubDlc/Kupido/pull/58) | Lokal geprüft |
| REQ-NF-01 | #5 | ebenda | JWT bei geschützten API-Aufrufen | `frontend/src/app/features/auth/auth.interceptor.spec.ts` | ebenda | Lokal geprüft |
| REQ-UI-02 | #5 | ebenda | Globale Fehler und Feldfehler | `frontend/src/app/core/api.spec.ts` · HTTP-Status, Netzwerk, Deduplizierung, Validierung und DOM von `UiToast` | ebenda | Lokal geprüft |
| REQ-UI-02 | #5 | ebenda | Anmeldung mit ungültigen Zugangsdaten | `frontend/e2e/api-client.spec.ts` bei 375 px und `frontend/src/app/features/auth/auth.service.spec.ts` | ebenda | Lokal geprüft |
| REQ-NF-04 | #6 | `6-compose/specs/devops/spec.md` | Frischer Start, Direktaufruf einer Angular-Route und unbekannter API-Pfad | `scripts/smoke-compose.sh` · REQ-NF-04; `backend/Kupido.Tests/` · Health und API-404 | [#11](https://github.com/JakubDlc/Kupido/pull/11), [#42](https://github.com/JakubDlc/Kupido/pull/42) | Teststatus siehe DevOps-Dokumentation |
| REQ-NF-05 | #7 | `7-ci-and-rules/specs/devops/spec.md` | Automatischer CI-Lauf | `.github/workflows/ci.yml` · Frontend build and tests, Backend build and tests, Compose smoke test | [PR zu #7](https://github.com/JakubDlc/Kupido/pulls?q=is%3Apr+head%3Afeature%2F7-ci-and-rules) | CI-Lauf siehe PR |
| REQ-NF-05 | #7 | ebenda | Merge-Sperre und Branch-Schutz | Effektive Regeln über GitHub API und Merge-Sperre im PR prüfen, siehe `docs/ci.md` | [PR zu #7](https://github.com/JakubDlc/Kupido/pulls?q=is%3Apr+head%3Afeature%2F7-ci-and-rules) | Blockiert bis zur Owner-Freigabe |
| REQ-NF-03 | #7 | ebenda | Schwelle auswerten, Messdaten fehlen, fachliche Service-Schicht fehlt | `scripts/test_service_coverage.py` · fünf `test_REQ_NF_03_*`-Tests und Coverlet-Auswertung im Backend-Job | [PR zu #7](https://github.com/JakubDlc/Kupido/pulls?q=is%3Apr+head%3Afeature%2F7-ci-and-rules) | Prüfskript lokal getestet. Messung und Laufstatus siehe Arbeitsprotokoll. |
| REQ-NF-04 | #8 | `8-demo-data/specs/demo-fixtures/spec.md` | Österreichische Inserate zur Vorbereitung einer Demo prüfen | `demo/kupido-demo.test.mjs` · Austrian listings ready for a demo | [#9](https://github.com/JakubDlc/Kupido/pull/9) | Vorlage lokal geprüft. EF-Integration offen. |
| REQ-NF-04 | #8 | ebenda | Referenzen für eine wiederholte Integration prüfen | `demo/kupido-demo.test.mjs` · unique integration keys, valid references and fictional accounts | [#9](https://github.com/JakubDlc/Kupido/pull/9) | Referenzen lokal geprüft |
