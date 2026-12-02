# Tasks

## 1. Workflow

- [ ] 1.1 `.github/workflows/backend-coverage.yml` mit Test-Lauf und Coverage-Sammlung anlegen; ein Test-PR zeigt einen grünen Lauf
- [ ] 1.2 ReportGenerator-Schritt, Job-Zusammenfassung und Artefakt `coverage-report` (`if: always()`) ergänzen; im Test-PR ist das Artefakt herunterladbar und die Zusammenfassung zeigt die Service-Abdeckung (REQ-NF-03)

## 2. Schwelle Service-Schicht

- [ ] 2.1 Schwellen-Schritt für `Kupido.Api.Services` mit 70 % umsetzen und lokal mit einem Beispiel-Cobertura über und unter 70 % prüfen (Exit-Code 0 bzw. 1) (REQ-NF-03)
- [ ] 2.2 Nachweis im Test-PR: ein absichtlich fehlschlagender Test lässt den Check fehlschlagen, das Artefakt wird trotzdem hochgeladen; Lauf-Links im PR dokumentieren (REQ-NF-03)

## 3. Doku

- [ ] 3.1 Abschnitt „Coverage in CI“ in `docs/testing.md` (wo der Bericht zu finden ist, wie die Schwelle gilt); Link aus dem README

## 4. Abschluss

- [ ] 4.1 `docker compose up` startet weiterhin, `dotnet build backend` und `dotnet test backend` sind grün, der Coverage-Workflow ist im PR grün
