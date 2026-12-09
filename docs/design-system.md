# Gemeinsame UI-Komponenten

Die CSS-Variablen in `frontend/src/styles.css` steuern die Gestaltung. Standalone-Komponenten und Direktiven unter `frontend/src/app/shared/ui.ts` nutzen diese Variablen. Mit `npm start` ist die Entwicklungsübersicht unter `/dev/ui` erreichbar.

| Bereich | Angular-Import und Verwendung |
| --- | --- |
| Aktionen | `UiButton` für `<button uiButton variant="primary" [busy]="saving()">Speichern</button>`. Weitere Varianten sind secondary, outline und danger. |
| Formulare | `UiField` für Label und Fehler, `UiControl` für native Eingabe, Textarea und Select, `UiCheckbox` für ein Checkbox-Label. Native Inputs unterstützen Reactive Forms, Template-driven Forms, required und disabled. |
| Dialog | `UiDialog` mit einem Titel und einem Template-Ref. `dialog.open()` öffnet den nativen modalen Dialog. Escape schließt ihn, der Browser verwaltet den Fokus. |
| Rückmeldung | `UiBadge`, `UiSpinner`, `UiAlert`, `UiEmpty` und `UiToast` für Zustandsanzeige, Meldungen und fehlende Ergebnisse. |
| Datenanzeige | `UiCard`, `UiListingCard`, `UiImage` und `UiPrice`. Die Inseratkarte akzeptiert Bild, Alternativtext, Titel, Preis als Zahl, Ort und Zustand. `UiPagination` gibt die gewählte Seite aus. |

```html
<ui-field fieldId="title" label="Titel" required [error]="titleError()">
  <input uiInput id="title" formControlName="title" required
    [attr.aria-invalid]="!!titleError()"
    [attr.aria-describedby]="titleError() ? 'title-error' : null">
</ui-field>

<ui-pagination [page]="page()" [pageCount]="pageCount()" (pageChange)="load($event)" />
```

Der Eingabewert bleibt im Formular des Features. Das Feature liefert auch Daten, Bilder und Seitenzahl. Bei einem fehlenden oder nicht ladbaren Bild zeigt `UiImage` einen Textplatzhalter. Der Preis ist auf EUR und `de-AT` ausgelegt.

## Nachweis für Issue #4

Die Komponenten verwenden die Farb-, Abstands-, Typografie- und Radius-Tokens der vorhandenen Angular-Shell. Die Kartenansicht kombiniert allgemeine Komponenten. Das aufrufende Feature steuert beispielsweise Sichtbarkeit und Fokus nach dem Schließen eines Toasts. In der Vorschau erhält der Auslöser den Fokus zurück.

| REQ-UI-01, Szenario | Geprüft durch |
| --- | --- |
| Aktionen, Formulare und Dialoge per Tastatur | `frontend/e2e/ui-components.spec.ts` bei 375 px und `frontend/src/app/shared/ui.spec.ts` für native Semantik |
| Karten, Rückmeldungen und Seitennavigation | Playwright bei 375, 768 und 1440 px für Karten, Preis, Bildplatzhalter, Badges, Status und Seitengrenzen. Unit-Tests für Bildfehler, Ersatzquelle und null Seiten. |
| Entwicklungsübersicht | Playwright öffnet `/dev/ui` im Entwicklungsserver. Der lokale Compose-Smoke-Lauf prüft in Chromium die Fallback-Ansicht im Produktionscontainer. |

Für die Präsentation `npm start` aus `frontend/` starten und `/dev/ui` öffnen. Bei 375 px den Dialog öffnen, mit Escape schließen, den wiederhergestellten Fokus zeigen und die Seitennavigation bis zur letzten Seite bedienen. In [OpenSpec](../openspec/changes/4-ui-components/specs/ui/spec.md) stehen die Szenarien und in [Arbeitsprotokoll](person-e-worklog.md) die Prüfergebnisse.

[Issue #4](https://github.com/JakubDlc/Kupido/issues/4)
