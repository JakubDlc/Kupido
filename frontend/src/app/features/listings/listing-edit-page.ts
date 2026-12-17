import { Component, inject, OnInit, signal } from '@angular/core';
import {
  AbstractControl,
  FormBuilder,
  FormControl,
  ReactiveFormsModule,
  ValidationErrors,
  Validators,
} from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { ApiError } from '../../core/api';
import { NotificationService } from '../../core/notifications';
import { AuthService } from '../auth/auth.service';
import { UiAlert, UiButton, UiControl, UiField, UiSpinner } from '../../shared/ui';
import { Listing, ListingDetail, UpdateListing } from './listing.models';
import { ListingService } from './listing.service';

const maximumImages = 5;
const minimumPrice = 0.01;
const maximumPrice = 1_000_000;
// Bestehende Uploads liegen unter /api/images/..., URLs dürfen externe Adressen sein.
const imageUrlPattern = /^(https?:\/\/\S+|\/api\/images\/\S+)$/;

const fieldsWithErrors = ['title', 'description', 'price', 'category', 'location', 'condition'] as const;
type FieldWithError = (typeof fieldsWithErrors)[number];

/** Die API behandelt reine Leerzeichen wie ein fehlendes Pflichtfeld. */
function notBlank(control: AbstractControl): ValidationErrors | null {
  const value: unknown = control.value;
  return typeof value === 'string' && value.trim().length === 0 ? { blank: true } : null;
}

/** Id des angemeldeten Benutzers aus dem Claim `sub`; Rechte prüft der Server. */
function subject(token: string | null): string | null {
  const payload = token?.split('.')[1];
  if (!payload) return null;
  try {
    const json = atob(payload.replace(/-/g, '+').replace(/_/g, '/'));
    const sub: unknown = JSON.parse(json).sub;
    return typeof sub === 'string' && sub ? sub : null;
  } catch {
    return null;
  }
}

@Component({
  selector: 'app-listing-edit-page',
  imports: [ReactiveFormsModule, RouterLink, UiAlert, UiButton, UiControl, UiField, UiSpinner],
  templateUrl: './listing-edit-page.html',
  styles: `
    :host {
      display: block;
    }

    .edit-page {
      max-width: 52rem;
      margin-inline: auto;
    }

    .edit-panel {
      display: grid;
      gap: var(--space-5, 1.5rem);
    }

    header p {
      color: var(--color-muted);
      margin: var(--space-1, 0.25rem) 0 0;
    }

    h1 {
      margin: 0;
      font-size: clamp(1.75rem, 4vw, 2.5rem);
      letter-spacing: -0.035em;
    }

    .eyebrow {
      color: var(--color-accent);
      font-size: 0.75rem;
      font-weight: 700;
      letter-spacing: 0.08em;
    }

    form {
      display: grid;
      gap: var(--space-5, 1.5rem);
    }

    .form-section {
      display: grid;
      gap: var(--space-4, 1rem);
      padding: clamp(1rem, 4vw, 2rem);
    }

    .form-section h2 {
      margin: 0;
      font-size: 1.15rem;
    }

    .grid {
      display: grid;
      gap: var(--space-4, 1rem);
      grid-template-columns: repeat(auto-fit, minmax(min(100%, 15rem), 1fr));
    }

    .images {
      background: var(--color-surface);
      border: 1px solid var(--color-border);
      border-radius: var(--radius-lg);
      display: grid;
      gap: var(--space-3, 0.75rem);
      margin: 0;
      min-width: 0;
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
      justify-content: space-between;
      padding: 1rem;
    }

    .cancel {
      color: var(--color-muted);
    }

    @media (max-width: 480px) {
      .image-row {
        grid-template-columns: 1fr;
      }

      .actions {
        align-items: stretch;
        flex-direction: column;
      }
    }
  `,
})
export class ListingEditPage implements OnInit {
  private readonly listings = inject(ListingService);
  private readonly formBuilder = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly auth = inject(AuthService);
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
  protected readonly loading = signal(true);
  protected readonly saving = signal(false);
  protected readonly errorMessage = signal('');
  protected readonly fieldErrors = signal<Partial<Record<FieldWithError, string>>>({});
  protected submitted = false;
  private listingId: string | null = null;

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (!id) {
      this.errorMessage.set('Dieses Inserat gibt es nicht (mehr).');
      this.loading.set(false);
      return;
    }
    this.listingId = id;

    this.listings.getById(id).subscribe({
      next: (listing: ListingDetail) => {
        if (!this.isOwner(listing)) {
          this.errorMessage.set('Du darfst nur deine eigenen Inserate bearbeiten.');
          this.loading.set(false);
          return;
        }
        this.fillForm(listing);
        this.loading.set(false);
      },
      error: (error: unknown) => {
        if (error instanceof ApiError && error.status === 404) {
          this.errorMessage.set('Dieses Inserat gibt es nicht (mehr).');
        } else if (error instanceof ApiError && error.status === 401) {
          this.errorMessage.set('Du musst angemeldet sein, um dieses Inserat zu bearbeiten.');
        } else {
          this.errorMessage.set('Das Inserat konnte nicht geladen werden.');
        }
        this.loading.set(false);
      },
    });
  }

  protected submit(): void {
    this.submitted = true;
    this.errorMessage.set('');
    this.fieldErrors.set({});

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    if (this.saving() || !this.listingId) {
      return;
    }

    const value = this.form.getRawValue();
    const payload: UpdateListing = {
      title: value.title.trim(),
      description: value.description.trim(),
      price: value.price!,
      category: value.category.trim(),
      location: value.location.trim(),
      condition: value.condition.trim(),
      imageUrls: value.imageUrls.map(url => url.trim()).filter(url => url.length > 0),
    };

    this.saving.set(true);
    this.listings.update(this.listingId, payload).subscribe({
      next: (listing: Listing) => {
        this.saving.set(false);
        this.notifications.show('Inserat gespeichert.', 'success');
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
    return this.imageInvalid(index) ? 'Bitte gib eine vollständige URL an (http://, https:// oder /api/images/...).' : '';
  }

  private isOwner(listing: ListingDetail): boolean {
    const userId = subject(this.auth.token());
    return userId !== null && userId === listing.sellerId;
  }

  private fillForm(listing: ListingDetail): void {
    this.form.patchValue({
      title: listing.title,
      description: listing.description,
      price: listing.price,
      category: listing.category,
      location: listing.location,
      condition: listing.condition,
    });
    this.imageUrls.clear();
    for (const url of listing.imageUrls.slice(0, maximumImages)) {
      this.imageUrls.push(this.formBuilder.nonNullable.control(url, [Validators.pattern(imageUrlPattern)]));
    }
  }

  private showFailure(error: unknown): void {
    if (!(error instanceof ApiError)) {
      this.errorMessage.set('Das Inserat konnte nicht gespeichert werden. Bitte versuche es erneut.');
      return;
    }
    if (error.status === 401) {
      this.errorMessage.set('Du musst angemeldet sein, um dieses Inserat zu bearbeiten.');
      return;
    }
    if (error.status === 403) {
      this.errorMessage.set('Du darfst nur deine eigenen Inserate bearbeiten.');
      return;
    }
    if (error.status === 404) {
      this.errorMessage.set('Dieses Inserat gibt es nicht (mehr).');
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
