import { Component, inject, signal } from '@angular/core';
import {
  AbstractControl,
  FormBuilder,
  FormControl,
  ReactiveFormsModule,
  ValidationErrors,
  Validators,
} from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ApiError } from '../../core/api';
import { NotificationService } from '../../core/notifications';
import { UiAlert, UiButton, UiControl, UiField } from '../../shared/ui';
import { CreateListing, Listing } from './listing.models';
import { ListingService } from './listing.service';

const maximumImages = 5;
const minimumPrice = 0.01;
const maximumPrice = 1_000_000;
const imageUrlPattern = /^https?:\/\/\S+$/;

const fieldsWithErrors = ['title', 'description', 'price', 'category', 'location', 'condition'] as const;
type FieldWithError = (typeof fieldsWithErrors)[number];

/** Die API behandelt reine Leerzeichen wie ein fehlendes Pflichtfeld. */
function notBlank(control: AbstractControl): ValidationErrors | null {
  const value: unknown = control.value;
  return typeof value === 'string' && value.trim().length === 0 ? { blank: true } : null;
}

@Component({
  selector: 'app-listing-create-page',
  imports: [ReactiveFormsModule, RouterLink, UiAlert, UiButton, UiControl, UiField],
  templateUrl: './listing-create-page.html',
  styles: `
    :host {
      display: block;
    }

    .create-panel {
      display: grid;
      gap: var(--space-5, 1.5rem);
    }

    header p {
      color: var(--color-muted);
      margin: var(--space-1, 0.25rem) 0 0;
    }

    h1 {
      margin: 0;
    }

    form {
      display: grid;
      gap: var(--space-5, 1.5rem);
    }

    .grid {
      display: grid;
      gap: var(--space-4, 1rem);
      grid-template-columns: repeat(auto-fit, minmax(min(100%, 15rem), 1fr));
    }

    .images {
      border: 1px solid var(--color-border);
      border-radius: var(--radius-md, 0.625rem);
      display: grid;
      gap: var(--space-3, 0.75rem);
      margin: 0;
      padding: var(--space-4, 1rem);
    }

    .images legend {
      font-weight: var(--weight-medium, 550);
      padding-inline: var(--space-1, 0.25rem);
    }

    .image-row {
      align-items: end;
      display: grid;
      gap: var(--space-3, 0.75rem);
      grid-template-columns: minmax(0, 1fr) auto;
    }

    .images .ui-button {
      justify-self: start;
    }

    .actions {
      align-items: center;
      display: flex;
      flex-wrap: wrap;
      gap: var(--space-4, 1rem);
    }

    .create-page { max-width: 52rem; margin-inline: auto; }
    .create-panel > header h1 { font-size: clamp(1.75rem, 4vw, 2.5rem); letter-spacing: -.035em; }
    .eyebrow { font-size: .75rem; color: var(--color-accent); font-weight: 700; letter-spacing: .08em; }
    .form-section { display: grid; gap: var(--space-4); padding: clamp(1rem, 4vw, 2rem); }
    .form-section h2 { margin: 0; font-size: 1.15rem; }
    .images { background: var(--color-surface); border-radius: var(--radius-lg); min-width: 0; }
    .actions { padding: 1rem; justify-content: space-between; }
    @media (max-width: 480px) { .image-row { grid-template-columns: 1fr; } .actions { align-items: stretch; flex-direction: column; } }
    .cancel {
      color: var(--color-muted);
    }
  `,
})
export class ListingCreatePage {
  private readonly listings = inject(ListingService);
  private readonly formBuilder = inject(FormBuilder);
  private readonly router = inject(Router);
  private readonly notifications = inject(NotificationService);

  protected readonly maxImages = maximumImages;
  protected readonly imageUrls = this.formBuilder.array<FormControl<string>>([]);
  protected readonly form = this.formBuilder.group({
    title: this.formBuilder.nonNullable.control('', [
      Validators.required,
      Validators.maxLength(100),
      notBlank,
    ]),
    description: this.formBuilder.nonNullable.control('', [
      Validators.required,
      Validators.maxLength(4000),
      notBlank,
    ]),
    price: this.formBuilder.control<number | null>(null, [
      Validators.required,
      Validators.min(minimumPrice),
      Validators.max(maximumPrice),
    ]),
    category: this.formBuilder.nonNullable.control('', [
      Validators.required,
      Validators.maxLength(50),
      notBlank,
    ]),
    location: this.formBuilder.nonNullable.control('', [
      Validators.required,
      Validators.maxLength(100),
      notBlank,
    ]),
    condition: this.formBuilder.nonNullable.control('', [
      Validators.required,
      Validators.maxLength(50),
      notBlank,
    ]),
    imageUrls: this.imageUrls,
  });
  protected readonly saving = signal(false);
  protected readonly errorMessage = signal('');
  protected readonly fieldErrors = signal<Partial<Record<FieldWithError, string>>>({});
  protected submitted = false;

  protected submit(): void {
    this.submitted = true;
    this.errorMessage.set('');
    this.fieldErrors.set({});

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    if (this.saving()) {
      return;
    }

    const value = this.form.getRawValue();
    const payload: CreateListing = {
      title: value.title.trim(),
      description: value.description.trim(),
      price: value.price!,
      category: value.category.trim(),
      location: value.location.trim(),
      condition: value.condition.trim(),
      imageUrls: value.imageUrls.map(url => url.trim()).filter(url => url.length > 0),
    };

    this.saving.set(true);
    this.listings.create(payload).subscribe({
      next: (listing: Listing) => {
        this.saving.set(false);
        this.notifications.show('Inserat erstellt.', 'success');
        void this.router.navigate(['/listings', listing.id]);
      },
      error: (error: unknown) => {
        this.saving.set(false);
        this.showFailure(error);
      },
    });
  }

  protected addImage(): void {
    if (this.imageUrls.length >= maximumImages) {
      return;
    }
    this.imageUrls.push(this.formBuilder.nonNullable.control('', [Validators.pattern(imageUrlPattern)]));
  }

  protected removeImage(index: number): void {
    this.imageUrls.removeAt(index);
  }

  protected isInvalid(name: FieldWithError): boolean {
    const control = this.form.controls[name];
    return control.invalid && (control.touched || this.submitted);
  }

  protected messageFor(name: FieldWithError): string {
    const control = this.form.controls[name];
    const serverError = this.fieldErrors()[name] ?? '';

    if (!control.invalid || (!control.touched && !this.submitted)) {
      return serverError;
    }
    if (control.hasError('required') || control.hasError('blank')) {
      return 'Pflichtfeld.';
    }
    if (control.hasError('maxlength')) {
      return `Höchstens ${control.getError('maxlength').requiredLength} Zeichen.`;
    }
    if (control.hasError('min')) {
      return 'Der Preis muss mindestens 0,01 € betragen.';
    }
    if (control.hasError('max')) {
      return 'Der Preis darf höchstens 1.000.000 € betragen.';
    }
    return serverError || 'Bitte überprüfe dieses Feld.';
  }

  protected imageInvalid(index: number): boolean {
    const control = this.imageUrls.at(index);
    return !!control && control.invalid && (control.touched || this.submitted);
  }

  protected imageMessage(index: number): string {
    return this.imageInvalid(index) ? 'Bitte gib eine vollständige URL an (http:// oder https://).' : '';
  }

  private showFailure(error: unknown): void {
    if (!(error instanceof ApiError)) {
      this.errorMessage.set('Das Inserat konnte nicht gespeichert werden. Bitte versuche es erneut.');
      return;
    }

    const mapped = this.mapFieldErrors(error.fieldErrors);
    this.fieldErrors.set(mapped);

    if (Object.keys(mapped).length === 0) {
      this.errorMessage.set(error.message);
      return;
    }

    for (const name of Object.keys(mapped)) {
      this.form.get(name)?.markAsTouched();
    }
    this.errorMessage.set('Bitte überprüfe die markierten Felder.');
  }

  /** ProblemDetails-Schlüssel wie "Title" oder "$.price" auf die Formularfelder abbilden (REQ-UI-02). */
  private mapFieldErrors(
    source: Readonly<Record<string, readonly string[]>>,
  ): Partial<Record<FieldWithError, string>> {
    const mapped: Partial<Record<FieldWithError, string>> = {};
    for (const [field, messages] of Object.entries(source)) {
      const name = field.split('.').pop()?.replace(/\[\d+\]$/, '') ?? field;
      if (fieldsWithErrors.includes(name as FieldWithError) && messages.length > 0) {
        mapped[name as FieldWithError] = messages[0];
      }
    }
    return mapped;
  }
}
