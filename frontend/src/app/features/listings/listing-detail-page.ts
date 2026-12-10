import { DatePipe } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { ApiError } from '../../core/api';
import { FavoriteButton } from '../favorites/favorite-button';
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
      gap: var(--space-5, 2rem);
    }

    .actions {
      margin-top: var(--space-3, 1rem);
    }

    .meta {
      color: var(--color-muted);
      margin-block: var(--space-2, 0.5rem);
    }

    .gallery {
      display: grid;
      gap: var(--space-3, 1rem);
      grid-template-columns: repeat(auto-fit, minmax(14rem, 1fr));
    }

    h2 {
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
