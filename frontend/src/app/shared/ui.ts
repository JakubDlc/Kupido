import { CurrencyPipe, registerLocaleData } from '@angular/common';
import localeDeAt from '@angular/common/locales/de-AT';
import {
  booleanAttribute,
  Component,
  Directive,
  ElementRef,
  inject,
  input,
  output,
  viewChild,
} from '@angular/core';
import { RouterLink } from '@angular/router';

registerLocaleData(localeDeAt);

type ButtonVariant = 'primary' | 'secondary' | 'outline' | 'danger';

@Directive({
  selector: 'button[uiButton]',
  host: {
    class: 'ui-button',
    '[attr.data-variant]': 'variant()',
    '[attr.aria-busy]': 'busy() ? "true" : null',
    // Während busy kein natives disabled: Der Button behält so den Fokus (#81).
    '[attr.aria-disabled]': 'busy() && !disabled() ? "true" : null',
    '[disabled]': 'disabled()',
  },
})
export class UiButton {
  readonly variant = input<ButtonVariant>('primary');
  readonly busy = input(false, { transform: booleanAttribute });
  readonly disabled = input(false, { transform: booleanAttribute });

  constructor() {
    // Capture-Phase und Registrierung im Konstruktor: läuft vor jedem (click) des Aufrufers.
    // preventDefault verhindert auch das Absenden des Formulars (Klick oder Enter in einem Feld).
    inject<ElementRef<HTMLButtonElement>>(ElementRef).nativeElement.addEventListener(
      'click',
      event => {
        if (!this.busy()) return;
        event.preventDefault();
        event.stopImmediatePropagation();
      },
      { capture: true },
    );
  }
}

@Component({
  selector: 'ui-card',
  template: '<section><ng-content /></section>',
  host: { class: 'ui-card' },
})
export class UiCard {}

@Component({
  selector: 'ui-field',
  host: { class: 'ui-field' },
  template: `
    <label [for]="fieldId()">{{ label() }} @if (required()) { <span aria-hidden="true">*</span> }</label>
    <ng-content />
    @if (error()) { <p class="ui-field-error" [id]="fieldId() + '-error'">{{ error() }}</p> }
  `,
})
export class UiField {
  readonly fieldId = input.required<string>();
  readonly label = input.required<string>();
  readonly error = input('');
  readonly required = input(false, { transform: booleanAttribute });
}

@Directive({ selector: 'input[uiInput], textarea[uiTextarea], select[uiSelect]', host: { class: 'ui-control' } })
export class UiControl {}

@Directive({ selector: 'label[uiCheckbox]', host: { class: 'ui-checkbox' } })
export class UiCheckbox {}

@Component({
  selector: 'ui-badge',
  host: { class: 'ui-badge' },
  template: '<ng-content />',
})
export class UiBadge {}

@Component({
  selector: 'ui-dialog',
  imports: [UiButton],
  template: `
    <dialog #dialog class="ui-dialog" [attr.aria-label]="title()" (close)="closed.emit()">
      <h2>{{ title() }}</h2>
      <ng-content />
      <form method="dialog"><button uiButton variant="outline">Schließen</button></form>
    </dialog>
  `,
})
export class UiDialog {
  readonly title = input.required<string>();
  readonly closed = output<void>();
  private readonly dialog = viewChild.required<ElementRef<HTMLDialogElement>>('dialog');

  open() {
    this.dialog().nativeElement.showModal();
  }

  close() {
    this.dialog().nativeElement.close();
  }
}

@Component({
  selector: 'ui-spinner',
  host: { class: 'ui-spinner', role: 'status' },
  template: '<span class="ui-spinner-icon" aria-hidden="true"></span>{{ label() }}',
})
export class UiSpinner {
  readonly label = input('Wird geladen …');
}

@Component({
  selector: 'ui-alert',
  host: {
    class: 'ui-alert',
    '[attr.data-kind]': 'kind()',
    '[attr.role]': 'kind() === "error" ? "alert" : "status"',
  },
  template: '<ng-content />',
})
export class UiAlert {
  readonly kind = input<'error' | 'success' | 'info'>('error');
}

@Component({
  selector: 'ui-toast',
  imports: [UiAlert, UiButton],
  template: `
    <ui-alert [kind]="kind()" class="ui-toast">
      <span>{{ message() }}</span>
      <button uiButton variant="outline" type="button" aria-label="Meldung schließen" (click)="dismiss.emit()">×</button>
    </ui-alert>
  `,
})
export class UiToast {
  readonly message = input.required<string>();
  readonly kind = input<'error' | 'success' | 'info'>('info');
  readonly dismiss = output<void>();
}

@Component({
  selector: 'ui-empty',
  host: { class: 'ui-empty' },
  template: '<p><strong>{{ title() }}</strong></p><ng-content />',
})
export class UiEmpty {
  readonly title = input.required<string>();
}

@Component({
  selector: 'ui-price',
  imports: [CurrencyPipe],
  host: { class: 'ui-price' },
  template: '{{ value() | currency:"EUR":"symbol":"1.0-2":"de-AT" }}',
})
export class UiPrice {
  readonly value = input.required<number>();
}

@Component({
  selector: 'ui-image',
  host: { class: 'ui-image' },
  template: `
    @if (src() && failedSource !== src()) {
      <img [src]="src()" [alt]="alt()" loading="lazy" (error)="failedSource = src()">
    } @else {
      <span>Kein Foto verfügbar</span>
    }
  `,
})
export class UiImage {
  readonly src = input<string | null>(null);
  readonly alt = input('');
  protected failedSource: string | null = null;
}

@Component({
  selector: 'ui-listing-card',
  imports: [UiCard, UiImage, UiBadge, UiPrice, RouterLink],
  template: `
    <ui-card>
      <ui-image [src]="image()" [alt]="imageAlt()" />
      @if (link(); as target) {
        <h2><a class="ui-listing-card-link" [routerLink]="target">{{ title() }}</a></h2>
      } @else {
        <h2>{{ title() }}</h2>
      }
      <ui-price [value]="price()" />
      <p>{{ location() }}</p>
      <ui-badge>{{ condition() }}</ui-badge>
      <ng-content />
    </ui-card>
  `,
  host: { class: 'ui-listing-card' },
})
export class UiListingCard {
  readonly image = input<string | null>(null);
  readonly imageAlt = input('');
  readonly title = input.required<string>();
  readonly price = input.required<number>();
  readonly location = input.required<string>();
  readonly condition = input.required<string>();
  /** Optionales Link-Ziel des Titels (z. B. Detailseite). Ohne Link bleibt der Titel reiner Text. */
  readonly link = input<string | readonly unknown[] | null>(null);
}

@Component({
  selector: 'ui-pagination',
  imports: [UiButton],
  template: `
    @if (pageCount() > 0) {
      <nav class="ui-pagination" aria-label="Seitennavigation">
        <button uiButton type="button" variant="outline" [disabled]="page() <= 1"
          aria-label="Vorherige Seite" (click)="pageChange.emit(page() - 1)">‹</button>
        <span aria-current="page">Seite {{ page() }} von {{ pageCount() }}</span>
        <button uiButton type="button" variant="outline" [disabled]="page() >= pageCount()"
          aria-label="Nächste Seite" (click)="pageChange.emit(page() + 1)">›</button>
      </nav>
    }
  `,
})
export class UiPagination {
  readonly page = input.required<number>();
  readonly pageCount = input.required<number>();
  readonly pageChange = output<number>();
}
