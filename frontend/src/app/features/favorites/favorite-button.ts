import { Component, computed, effect, inject, input, signal, untracked } from '@angular/core';
import { Router } from '@angular/router';
import { UiButton } from '../../shared/ui';
import { AuthService } from '../auth/auth.service';
import { FavoritesService } from './favorites.service';

/** Merken-Button für ein Inserat (REQ-FAV-01). Gäste werden zur Anmeldung geschickt. */
@Component({
  selector: 'app-favorite-button',
  imports: [UiButton],
  template: `
    <button uiButton type="button" [variant]="favorite() ? 'primary' : 'outline'"
      [attr.aria-pressed]="favorite()" [busy]="busy()" [disabled]="waiting()"
      (click)="toggle()">
      <span aria-hidden="true">{{ favorite() ? '♥' : '♡' }}</span>
      {{ favorite() ? 'Gemerkt' : 'Merken' }}
    </button>
  `,
})
export class FavoriteButton {
  readonly listingId = input.required<string>();

  private readonly auth = inject(AuthService);
  private readonly favorites = inject(FavoritesService);
  private readonly router = inject(Router);

  protected readonly busy = signal(false);
  protected readonly favorite = computed(() => this.favorites.ids().has(this.listingId()));
  /** Eingeloggt, aber der Merk-Zustand ist noch nicht bekannt. */
  protected readonly waiting = computed(() => this.auth.signedIn() && !this.favorites.loaded());

  constructor() {
    effect(() => {
      if (this.auth.signedIn()) untracked(() => this.favorites.ensureLoaded());
    });
  }

  protected toggle(): void {
    if (!this.auth.signedIn()) {
      void this.router.navigate(['/login'], { queryParams: { returnUrl: this.router.url } });
      return;
    }
    if (this.busy() || this.waiting()) return;

    const id = this.listingId();
    this.busy.set(true);
    const request = this.favorite() ? this.favorites.remove(id) : this.favorites.add(id);
    // Fehlermeldung und Rollback übernimmt der Service.
    request.subscribe({ error: () => undefined }).add(() => this.busy.set(false));
  }
}
