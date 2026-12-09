import { Component, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import {
  UiAlert,
  UiBadge,
  UiButton,
  UiCard,
  UiCheckbox,
  UiControl,
  UiDialog,
  UiEmpty,
  UiField,
  UiListingCard,
  UiPagination,
  UiSpinner,
  UiToast,
} from '../../shared/ui';

@Component({
  imports: [
    FormsModule,
    UiAlert,
    UiBadge,
    UiButton,
    UiCard,
    UiCheckbox,
    UiControl,
    UiDialog,
    UiEmpty,
    UiField,
    UiListingCard,
    UiPagination,
    UiSpinner,
    UiToast,
  ],
  template: `
    <h1>Entwicklungsübersicht</h1>
    <div class="grid">
      <ui-card>
        <h2>Aktionen</h2>
        <div class="actions">
          <button #toastTrigger uiButton type="button" (click)="showToast.set(true)">Meldung zeigen</button>
          <button uiButton type="button" variant="secondary" (click)="dialog.open()">Dialog öffnen</button>
          <button uiButton type="button" variant="outline" disabled>Deaktiviert</button>
          <button uiButton type="button" variant="danger" busy>Wird gelöscht</button>
        </div>
        <ui-dialog #dialog title="Dialogvorschau"><p>Escape und Schließen beenden den Dialog.</p></ui-dialog>
        @if (showToast()) {
          <ui-toast kind="success" message="Die Meldung ist sichtbar." (dismiss)="showToast.set(false); toastTrigger.focus()" />
        }
      </ui-card>
      <ui-card>
        <h2>Formulare</h2>
        <div class="fields">
          <ui-field fieldId="title" label="Titel" required [error]="title() ? '' : 'Bitte gib einen Titel ein.'">
            <input id="title" uiInput required placeholder="z. B. Fahrrad" [ngModel]="title()"
              (ngModelChange)="title.set($event)" [attr.aria-invalid]="!title()"
              [attr.aria-describedby]="title() ? null : 'title-error'">
          </ui-field>
          <ui-field fieldId="description" label="Beschreibung">
            <textarea id="description" uiTextarea placeholder="Details zum Zustand"></textarea>
          </ui-field>
          <ui-field fieldId="condition" label="Zustand">
            <select id="condition" uiSelect><option>Gebraucht</option><option>Neuwertig</option></select>
          </ui-field>
          <label uiCheckbox><input type="checkbox">Abholung möglich</label>
        </div>
      </ui-card>
      <ui-listing-card title="Trekkingrad" [price]="120" location="Graz" condition="Gebraucht" />
      <ui-card>
        <h2>Statusanzeigen</h2>
        <div class="fields">
          <ui-badge>Beispiel</ui-badge>
          <ui-spinner />
          <ui-alert>Bitte überprüfe deine Eingaben.</ui-alert>
          <ui-empty title="Keine Ergebnisse">Ändere deine Suchkriterien.</ui-empty>
          <ui-pagination [page]="page()" [pageCount]="4" (pageChange)="page.set($event)" />
        </div>
      </ui-card>
    </div>
  `,
  styles: `
    :host { display: block; margin-inline: auto; width: min(100% - 2rem, 72rem); padding-block: 2rem; }
    .grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(min(100%, 20rem), 1fr)); gap: 1rem; }
    .fields { display: grid; gap: .65rem; }
    .actions { display: flex; flex-wrap: wrap; gap: .5rem; margin-block-end: 1rem; }
  `,
})
export class UiPreview {
  protected readonly title = signal('');
  protected readonly page = signal(1);
  protected readonly showToast = signal(false);
}
