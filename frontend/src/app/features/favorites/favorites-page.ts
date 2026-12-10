import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { UiAlert, UiButton, UiEmpty, UiImage, UiPagination, UiPrice, UiSpinner } from '../../shared/ui';
import { FavoriteItem, FavoritePage } from './favorites.models';
import { FavoritesService } from './favorites.service';

/** Seite „Merkliste“ unter /favorites (REQ-FAV-01). */
@Component({
  selector: 'app-favorites-page',
  imports: [RouterLink, UiAlert, UiButton, UiEmpty, UiImage, UiPagination, UiPrice, UiSpinner],
  template: `
    <div class="secondary-page">
      <section class="surface-panel" aria-labelledby="favorites-heading">
        <h1 id="favorites-heading">Merkliste</h1>

        @if (loading()) {
          <ui-spinner label="Lade Merkliste …" />
        } @else if (error()) {
          <ui-alert kind="error">{{ error() }}</ui-alert>
        } @else if (result(); as current) {
          @if (current.items.length === 0) {
            <ui-empty title="Deine Merkliste ist leer">
              <p>Merke dir Inserate mit dem Merken-Button, um sie hier wiederzufinden.</p>
              <a class="action action-primary" routerLink="/">Inserate entdecken</a>
            </ui-empty>
          } @else {
            <ul class="favorites">
              @for (favorite of current.items; track favorite.listingId) {
                <li>
                  <ui-image [src]="favorite.thumbnailUrl" [alt]="favorite.title" />
                  <div class="info">
                    <a [routerLink]="['/listings', favorite.listingId]">{{ favorite.title }}</a>
                    <ui-price [value]="favorite.price" />
                  </div>
                  <button uiButton type="button" variant="outline"
                    [busy]="removing() === favorite.listingId"
                    [attr.aria-label]="favorite.title + ' aus der Merkliste entfernen'"
                    (click)="remove(favorite)">Entfernen</button>
                </li>
              }
            </ul>
            <ui-pagination [page]="current.page" [pageCount]="pageCount()" (pageChange)="changePage($event)" />
          }
        }
      </section>
    </div>
  `,
  styles: `
    .favorites {
      display: grid;
      gap: var(--space-3, 1rem);
      list-style: none;
      margin: var(--space-4, 1.5rem) 0;
      padding: 0;
    }

    li {
      align-items: center;
      border-bottom: 1px solid var(--color-border);
      display: grid;
      gap: var(--space-3, 1rem);
      grid-template-columns: 6rem minmax(0, 1fr) auto;
      padding-block: var(--space-2, 0.5rem);
    }

    @media (max-width: 480px) {
      li { grid-template-columns: 4rem minmax(0, 1fr); }
      li button { grid-column: 2; justify-self: start; }
    }

    .info {
      display: grid;
      gap: var(--space-1, 0.25rem);
    }

    .info a {
      font-weight: 600;
    }
  `,
})
export class FavoritesPage implements OnInit {
  private readonly favorites = inject(FavoritesService);

  protected readonly result = signal<FavoritePage | null>(null);
  protected readonly loading = signal(true);
  protected readonly error = signal('');
  protected readonly removing = signal<string | null>(null);
  protected readonly pageCount = computed(() => {
    const current = this.result();
    return current ? Math.ceil(current.totalCount / current.pageSize) : 0;
  });

  ngOnInit(): void {
    this.load(1);
  }

  protected changePage(page: number): void {
    this.load(page);
  }

  protected remove(favorite: FavoriteItem): void {
    if (this.removing()) return;
    this.removing.set(favorite.listingId);
    // Fehlermeldung zeigt der Service; der Eintrag bleibt dann stehen.
    this.favorites.remove(favorite.listingId).subscribe({
      next: () => this.load(this.result()?.page ?? 1, true),
      error: () => undefined,
    }).add(() => this.removing.set(null));
  }

  private load(page: number, stepBackWhenEmpty = false): void {
    this.loading.set(this.result() === null);
    this.favorites.getPage(page).subscribe({
      next: result => {
        if (stepBackWhenEmpty && result.items.length === 0 && page > 1) {
          this.load(page - 1);
          return;
        }
        this.result.set(result);
        this.error.set('');
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Deine Merkliste konnte nicht geladen werden. Bitte versuche es später erneut.');
        this.loading.set(false);
      },
    });
  }
}
