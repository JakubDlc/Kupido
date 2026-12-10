import { Component, computed, input, model, output, signal } from '@angular/core';
import { UiAlert, UiButton, UiControl, UiField } from '../../shared/ui';
import { MAX_MESSAGE_LENGTH } from './messages.models';

let nextId = 0;

/**
 * Textfeld für eine Nachricht mit Zeichenzähler (REQ-MSG-01). Prüft Pflichttext und
 * Höchstlänge und meldet gültigen Text über `send`; senden und Fehler übernimmt der Aufrufer.
 */
@Component({
  selector: 'app-message-composer',
  imports: [UiAlert, UiButton, UiControl, UiField],
  template: `
    <form class="composer" novalidate (submit)="submit($event)">
      <ui-field [fieldId]="fieldId" [label]="label()" [error]="validation()" required>
        <textarea uiTextarea [id]="fieldId" name="content" rows="4"
          [attr.maxlength]="max" [value]="text()" (input)="onInput($event)"
          [attr.aria-invalid]="validation() ? 'true' : null"
          [attr.aria-describedby]="describedBy()"></textarea>
      </ui-field>
      <p class="counter" [id]="fieldId + '-counter'" aria-live="polite">{{ length() }} / {{ max }}</p>
      @if (error()) {
        <ui-alert kind="error">{{ error() }}</ui-alert>
      }
      <button uiButton type="submit" [busy]="busy()">{{ submitLabel() }}</button>
    </form>
  `,
  styles: `
    .composer { display: grid; gap: var(--space-2, 0.5rem); }
    .counter { color: var(--color-muted); font-size: 0.875rem; justify-self: end; margin: 0; }
    textarea { resize: vertical; width: 100%; }
    button { justify-self: start; }
  `,
})
export class MessageComposer {
  readonly label = input('Nachricht');
  readonly submitLabel = input('Senden');
  readonly busy = input(false);
  /** Fehlermeldung des Aufrufers (z. B. API-Fehler). */
  readonly error = input('');
  /** Eingegebener Text; der Aufrufer setzt ihn nach erfolgreichem Senden zurück. */
  readonly text = model('');
  readonly send = output<string>();

  protected readonly max = MAX_MESSAGE_LENGTH;
  protected readonly fieldId = `message-${++nextId}`;
  protected readonly validation = signal('');
  protected readonly length = computed(() => this.text().length);
  protected readonly describedBy = computed(() =>
    `${this.fieldId}-counter${this.validation() ? ` ${this.fieldId}-error` : ''}`);

  protected onInput(event: Event): void {
    this.text.set((event.target as HTMLTextAreaElement).value);
    if (this.validation()) this.validation.set('');
  }

  protected submit(event: Event): void {
    event.preventDefault();
    if (this.busy()) return;
    const content = this.text().trim();
    if (!content) {
      this.validation.set('Bitte gib eine Nachricht ein.');
      return;
    }
    if (this.text().length > this.max) {
      this.validation.set(`Eine Nachricht darf höchstens ${this.max} Zeichen lang sein.`);
      return;
    }
    this.validation.set('');
    this.send.emit(content);
  }
}
