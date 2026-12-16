# Tasks

## 1. Test

- [x] 1.1 Playwright-Test `frontend/e2e/listing-create.spec.ts` mit `REQ-INS-01` im Namen schreiben: Testbenutzer über die API registrieren und anmelden, Formular ausfüllen, absenden, Weiterleitung und Detailseite prüfen, Browserfehler sammeln

## 2. CI

- [x] 2.1 Frontend-Job um PostgreSQL-Service und .NET-Setup erweitern und die API im E2E-Schritt starten, auf `/api/health` warten und danach beenden

## 3. Abschluss

- [x] 3.1 `npm run build` und `npm test -- --watch=false` im Frontend sind grün
- [x] 3.2 `npm run test:e2e` läuft lokal mit API und Datenbank grün
- [x] 3.3 `dotnet build backend` und `dotnet test backend` sind grün
