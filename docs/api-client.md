# REST-Client und Meldungen

Feature-Services injizieren `ApiClient` für REQ-NF-01 und REQ-UI-02. `API_BASE_URL` verwendet standardmäßig `/api`. Sie kann per Dependency Injection durch einen anderen Pfad am selben Origin ersetzt werden.

```ts
private readonly api = inject(ApiClient);

load(page: number) {
  return this.api.get<ListingPage>('listings', { page, pageSize: 20 });
}
```

Der Client unterstützt GET, POST, PUT, PATCH und DELETE. Mehrere Query-Werte werden als wiederholte Parameter übertragen. POST, PUT und PATCH akzeptieren JSON und FormData. Der Browser setzt bei FormData den Content-Type mit Boundary. Dynamische Pfadsegmente mit `encodeURIComponent` kodieren. Der Client verweigert externe und aus der Basis herausführende Endpunkte.

`ApiError` enthält den HTTP-Status, eine deutsche Meldung und bei einer Validierungsantwort gegebenenfalls `fieldErrors`. Der Client verwendet feste Meldungen und neutrale Feldtexte. Der globale `NotificationOutlet` zeigt identische aktive Meldungen einmal über den gemeinsamen `UiToast` aus #4 an. Mit `{ notifyOnError: false }` übernimmt das Formular die Anzeige.

Login und Registrierung nutzen den Client mit Inline-Fehlern. Der bestehende JWT-Interceptor fügt Bearer-Token für Pfade unter der API-Basis hinzu. Login und Registrierung sind ausgenommen. `/api/auth/me` ist geschützt. Der Client normalisiert 401. Die Token-Verwaltung bleibt im Auth-Service und die Navigation zu geschützten Ansichten im Auth-Guard.

## Betrieb und Präsentation

- Entwicklung: `npm start` in `frontend/` liest `proxy.conf.json` und leitet `/api` an `127.0.0.1:5000` weiter. Das Backend kann am Host mit `dotnet run --project backend/Kupido.Api -- --urls http://127.0.0.1:5000` gestartet werden.
- Compose: Nginx leitet denselben relativen Pfad an `backend:8080` weiter. Der Browser nutzt den Origin des Frontends.
- Für die Präsentation den Browser-Test für den Login-401 und die Unit-Tests für den globalen Toast zeigen. Die Tests verifizieren die sichtbare deutsche Meldung, den Pfad und die Trennung von Inline- und Toast-Anzeige.

| Szenario | Nachweis |
| --- | --- |
| REQ-NF-01 Methoden und Nutzdaten | `frontend/src/app/core/api.spec.ts` und HTTP-Prüfungen durch Dev-Proxy und Compose |
| REQ-NF-01 JWT-Grenzen | `frontend/src/app/features/auth/auth.interceptor.spec.ts` |
| REQ-UI-02 Globale Fehler und Feldfehler | `frontend/src/app/core/api.spec.ts` mit DOM und gerendertem `UiToast` |
| REQ-UI-02 Login-401 | `frontend/src/app/features/auth/auth.service.spec.ts` und `frontend/e2e/api-client.spec.ts` bei 375 px |

[Issue #5](https://github.com/JakubDlc/Kupido/issues/5) · [OpenSpec-Szenarien](../openspec/changes/5-api-client/specs/ui/spec.md)
