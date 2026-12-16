## Kontext

Das Backend stellt REST unter `/api` bereit. Login, Registrierung und JWT-Interceptor existieren bereits. Die gemeinsame Komponente `UiToast` kommt aus Issue #4.

## Entscheidung

- `ApiClient` kapselt Angular HttpClient. Die relative Basis ist per DI konfigurierbar und Endpunkte werden segmentweise geprüft und kodiert.
- Der Fehlerinterceptor normalisiert Anfragen des gemeinsamen Clients. Er setzt feste deutsche Meldungen aus Status und gegebenenfalls Feldnamen zusammen. Die Outlet-Komponente verwendet `UiToast` aus #4. Sie hält aktiv angezeigte identische Meldungen zusammen.
- Login und Registrierung nutzen denselben Transport mit Inline-Fehlern. Der bestehende JWT-Interceptor bleibt für Token zuständig. Öffentliche Auth-Endpunkte und fremde URLs erhalten keinen Bearer-Header. Der Client führt keinen automatischen Logout aus.
- Der Angular-Entwicklungsserver und Nginx in Compose leiten `/api` an das jeweilige Backend weiter.

## Integration

Der bestehende Branch wurde zunächst auf die Basis von PR #54 aktualisiert. Während der Umsetzung wurde #54 nach einem menschlichen Review nach `main` gemergt. #5 verwendet daher die gemeinsame Toast-Komponente aus `main` und zielt selbst direkt auf `main`.
