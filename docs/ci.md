# CI und Repository-Regeln

## Prüfablauf

`Kupido CI` läuft bei Pull Requests gegen `main` und bei Pushes auf `main`. Jeder Job meldet seinen eigenen Status. Der Workflow benötigt Lesezugriff auf den Repository-Inhalt.

| Pflichtcheck | Prüfung |
| --- | --- |
| `Frontend build and tests` | Node 24.16.0 wie im Dockerfile, npm 12.2.2, npm-Cache am Lockfile, `npm ci`, Angular-Build, Vitest und Playwright mit Chromium |
| `Backend build and tests` | .NET 10, NuGet-Cache, Restore, Release-Build, xUnit inklusive PostgreSQL-Testcontainers, Coverage-Selbsttests und 70-Prozent-Grenze |
| `Compose smoke test` | Compose-Konfiguration, Image-Builds, Start mit Healthchecks, bestehendes Smoke-Skript für Frontend, API und PostgreSQL, Aufräumen des Testprojekts |

Der Backend-Job veröffentlicht TRX und Cobertura als Artefakt `backend-test-results`, soweit der Testlauf Dateien erzeugt hat. Die Job-Zusammenfassung zeigt die Anzahl abgedeckter und ausführbarer Zeilen sowie den Prozentsatz. Gemessen werden die fachlichen Implementierungen unter `backend/Kupido.Api/Services/`. Die Interfaces und die technische JWT-Erzeugung (`JwtTokenService.cs`) liegen außerhalb der Messung. Fehlende Berichte oder fehlende ausführbare Zeilen eines vorhandenen fachlichen Service lassen den Check fehlschlagen. Bei einer leeren fachlichen Schicht und einem vorhandenen Bericht meldet die Auswertung die Anforderung als noch nicht abnehmbar.

## Integration von Issue #7

[PR #10](https://github.com/JakubDlc/Kupido/pull/10) und [PR #11](https://github.com/JakubDlc/Kupido/pull/11) sind gemergt. #10 ging nach `main`, #11 zunächst nach `feature/3-frontend-shell`. [PR #42](https://github.com/JakubDlc/Kupido/pull/42) lieferte die weitere Integration der Compose-Umgebung in `main`. [PR #51](https://github.com/JakubDlc/Kupido/pull/51) für [Issue #7](https://github.com/JakubDlc/Kupido/issues/7) wurde nach erfolgreichem PR-Lauf von Nail-bsc in `main` gemergt. Der Push-Lauf auf `main` war ebenfalls erfolgreich. GitHub zeigt für #51 kein Review und `main` hat weiterhin kein aktives Ruleset. Der Owner kann die drei erfolgreichen Checks jetzt als Pflichtchecks eintragen und die Merge-Sperre am nächsten regulären PR prüfen. Nach der Verifikation kann der offene OpenSpec-Task abgeschlossen und der Change archiviert werden.

## Ruleset für `main` durch JakubDlc

Die Bestandsaufnahme vom 3. Dezember 2026 ergab `protected: false`, keine effektiven Regeln für `main` und keine Repository-Rulesets. Die klassische Protection-Abfrage lieferte HTTP 404. FeReiter besitzt Repository-Schreibzugriff und Projekt-Schreibzugriff. Für Repository-Regeln braucht es JakubDlc oder eine entsprechend berechtigte Person. Die Einrichtung erfolgt nach Owner-Freigabe.

1. Nach den erfolgreichen CI-Läufen von Issue #7 im Repository **Settings → Rules → Rulesets → New branch ruleset** wählen. Das Ruleset beispielsweise `Protect main` nennen und als Ziel exakt `main` hinzufügen.
2. Die Bypass-Liste leer lassen. **Restrict deletions** und **Block force pushes** aktivieren.
3. **Require a pull request before merging** aktivieren. Eine erforderliche Approval einstellen, **Dismiss stale pull request approvals when new commits are pushed**, **Require approval of the most recent reviewable push** und **Require conversation resolution before merging** aktivieren. Die Freigabe erteilt ein unabhängiges menschliches Teammitglied.
4. **Require status checks to pass** aktivieren. Die drei Job-Namen aus der Tabelle exakt übernehmen und **GitHub Actions** als Quelle festlegen, sofern auswählbar. **Require branches to be up to date before merging** aktivieren, damit die Prüfungen die aktuelle Basis abdecken.
5. Enforcement auf **Active** setzen und speichern. Vor dem nächsten Merge nach `main` die effektiven Regeln mit den folgenden Abfragen kontrollieren.

   ```bash
   gh api repos/JakubDlc/Kupido/branches/main --jq .protected
   gh api repos/JakubDlc/Kupido/rulesets
   gh api repos/JakubDlc/Kupido/rules/branches/main
   gh pr checks <offene-PR-Nummer> --repo JakubDlc/Kupido --required
   ```

6. Erwartet sind `protected: true`, ein aktives Ruleset und effektive Regeln `pull_request`, `required_status_checks`, `deletion` und `non_fast_forward`. Unter `pull_request` insbesondere die Mindestzahl der Approvals, die Freigabe des letzten relevanten Pushes und die Review-Thread-Auflösung prüfen. Unter `required_status_checks` die drei Namen samt Quelle abgleichen. Im Merge-Bereich eines offenen PRs die Sperre vor der ersten Approval und bei offenen Review-Threads kontrollieren. Fehlende oder fehlgeschlagene Checks lassen sich bei einem regulären PR mit entsprechendem Check-Status prüfen. Den Branch-Schutz anhand der effektiven Regeln verifizieren, ohne Push, Force-Push oder Löschung auf `main` auszuführen. Die Prüfung im Issue dokumentieren.
7. Issue #7 im [Kupido Project](https://github.com/users/JakubDlc/projects/2) während der Prüfung auf **In review** lassen. **Done** setzt die verifizierten Regeln, den Merge und die Abnahme voraus.

[Offizielle GitHub-Dokumentation zu Rulesets](https://docs.github.com/en/repositories/configuring-branches-and-merges-in-your-repository/managing-rulesets/creating-rulesets-for-a-repository)

## Lokale Compose-Prüfung

Aus dem Repository-Root ausführen. Einen freien Port wählen. Der generierte Projektname begrenzt das Aufräumen auf die Ressourcen dieses Laufs.

```bash
(
  set -e
  export COMPOSE_PROJECT_NAME="kupido-ci-local-$(date +%s)-$$"
  export KUPIDO_PORT=18707
  trap 'docker compose down --volumes --remove-orphans' EXIT
  docker compose config --quiet
  docker compose build
  docker compose up -d --wait --wait-timeout 120
  bash scripts/smoke-compose.sh
)
```

## Präsentation

Im Pull Request unter **Checks** zeigen, welche Schritte in jedem Job laufen. Die Coverage-Zusammenfassung belegt die Zeilenabdeckung der Services. Der Compose-Job belegt den Zugriff auf die API über den Frontend-Proxy und die SQL-Abfrage. Im Merge-Bereich zeigen, wie GitHub Pflichtchecks und Review verlangt.
