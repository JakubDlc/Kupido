import { DatePipe } from '@angular/common';
import { Component, computed, effect, inject, OnInit, signal, untracked } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { ApiError } from '../../core/api';
import { AuthService } from '../auth/auth.service';
import { FavoriteButton } from '../favorites/favorite-button';
import { FavoritesService } from '../favorites/favorites.service';
import { ContactSellerForm } from '../messages/contact-seller-form';
import { UiAlert, UiBadge, UiImage, UiPrice, UiSpinner } from '../../shared/ui';
import { ListingDetail } from './listing.models';
import { ListingService } from './listing.service';

@Component({
  selector: 'app-listing-detail-page',
  imports: [ContactSellerForm, DatePipe, FavoriteButton, RouterLink, UiAlert, UiBadge, UiImage, UiPrice, UiSpinner],
  templateUrl: './listing-detail-page.html',
  styles: `
    .listing-detail {
      display: grid;
      gap: 1.5rem;
      grid-template-columns: minmax(0, 1.15fr) minmax(0, 1fr);
      align-items: start;
    }

    .actions {
      margin-top: var(--space-3, 1rem);
    }

    .favorite-count {
      color: var(--color-muted);
      font-size: var(--font-sm);
      margin: var(--space-2, 0.5rem) 0 0;
    }

    .meta {
      color: var(--color-muted);
      margin-block: var(--space-2, 0.5rem);
    }

    .gallery {
      --image-fit: contain;
      display: grid;
      gap: var(--space-3, 1rem);
      grid-template-columns: repeat(2, minmax(0, 1fr));
      padding: 1rem;
      background: var(--color-surface);
      border: 1px solid var(--color-border);
      border-radius: var(--radius-lg);
    }

    .detail-info { display: grid; gap: 1rem; min-width: 0; }
    .surface-panel { padding: 1.5rem; }
    .back-link { display: inline-block; text-decoration: none; margin-bottom: 1.25rem; font-weight: 600; }
    .gallery ui-image:first-child { grid-column: 1 / -1; }
    .summary h1 { font-size: clamp(1.65rem, 3vw, 2.5rem); letter-spacing: -.04em; line-height: 1.15; }
    .summary ui-price { display: block; color: var(--color-accent); font-size: 1.75rem; margin-top: 1rem; }
    .description p { white-space: pre-wrap; }
    @media (max-width: 760px) { .listing-detail { grid-template-columns: 1fr; } }
    h2 { font-size: 1.15rem;
      margin-block: 0 var(--space-2, 0.5rem);
    }

    dl > div {
      display: flex;
      gap: 1rem;
      justify-content: space-between;
      padding-block: 0.4rem;
      border-bottom: 1px solid var(--color-border);
    }

    dt {
      color: var(--color-muted);
    }

    dd {
      margin: 0;
      font-weight: 600;
    }
  `,
})
export class ListingDetailPage implements OnInit {
  private readonly listings = inject(ListingService);
  private readonly route = inject(ActivatedRoute);
  protected readonly listing = signal<ListingDetail | null>(null);
  protected readonly loading = signal(true);
  protected readonly error = signal('');

  private readonly auth = inject(AuthService);
  private readonly favorites = inject(FavoritesService);
  /** Ob der Benutzer das Inserat beim Laden selbst gemerkt hatte; `null`, solange das nicht bekannt ist. */
  private readonly ownFavoriteAtLoad = signal<boolean | null>(null);

  /**
   * Anzahl der Merkungen (REQ-FAV-02). Die API-Zahl enthält den eigenen Favoriten vom Zeitpunkt des Ladens;
   * der aktuelle eigene Zustand kommt aus dem FavoritesService, damit Merken/Entfernen sofort sichtbar sind.
   */
  protected readonly favoriteCount = computed(() => {
    const item = this.listing();
    if (!item) return 0;
    const ownAtLoad = this.ownFavoriteAtLoad();
    if (ownAtLoad === null) return item.favoriteCount;
    const ownNow = this.favorites.ids().has(item.id);
    return Math.max(0, item.favoriteCount - Number(ownAtLoad) + Number(ownNow));
  });

  protected readonly favoriteCountText = computed(() => {
    const count = this.favoriteCount();
    if (count <= 0) return '';
    return count === 1 ? '1 Person hat das gemerkt' : `${count} Personen haben das gemerkt`;
  });

  constructor() {
    // Eigenen Merk-Zustand einmal festhalten, sobald Inserat und eigene Favoriten bekannt sind.
    effect(() => {
      const item = this.listing();
      if (!item || !this.auth.signedIn() || !this.favorites.loaded()) return;
      untracked(() => {
        if (this.ownFavoriteAtLoad() === null) this.ownFavoriteAtLoad.set(this.favorites.ids().has(item.id));
      });
    });
  }

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (!id) {
      this.error.set('Dieses Inserat gibt es nicht (mehr).');
      this.loading.set(false);
      return;
    }

    this.listings.getById(id).subscribe({
      next: listing => {
        this.listing.set(listing);
        this.loading.set(false);
      },
      error: (error: unknown) => {
        this.error.set(
          error instanceof ApiError && error.status === 404
            ? 'Dieses Inserat gibt es nicht (mehr).'
            : 'Das Inserat konnte nicht geladen werden.',
        );
        this.loading.set(false);
      },
    });
  }
}
