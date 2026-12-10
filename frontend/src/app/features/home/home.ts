import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import {
  UiAlert,
  UiEmpty,
  UiListingCard,
  UiPagination,
  UiSpinner,
} from '../../shared/ui';
import { FavoriteButton } from '../favorites/favorite-button';
import {
  ListingSearchItem,
  ListingSearchParams,
  ListingSearchService,
} from './listing-search.service';

@Component({
  standalone: true,
  imports: [CommonModule, FavoriteButton, FormsModule, RouterLink, UiAlert, UiEmpty, UiListingCard, UiPagination, UiSpinner],
  template: `
    <section class="hero">
      <div class="hero-content">
        <h1>Gebrauchtes kaufen und verkaufen.</h1>
        <p>Der Kleinanzeigen-Marktplatz für Dinge, die du weitergeben möchtest.</p>
        <a class="action action-primary" routerLink="/listings/create">Inserat erstellen</a>
      </div>
    </section>
    <section class="overview" aria-labelledby="listing-heading">
      <div class="overview-heading">
        <div>
          <p class="eyebrow">Marktplatz</p>
          <h2 id="listing-heading">Aktuelle Inserate</h2>
        </div>
        <span>{{ result?.totalCount ?? 0 }} Treffer</span>
      </div>

      <form class="filters" (ngSubmit)="applyFilters()">
        <label>
          <span>Suche</span>
          <input type="search" [(ngModel)]="query" name="query" placeholder="Was suchst du?" />
        </label>
        <label>
          <span>Kategorie</span>
          <input type="text" [(ngModel)]="category" name="category" placeholder="Alle Kategorien" />
        </label>
        <label>
          <span>Ort</span>
          <input type="text" [(ngModel)]="location" name="location" placeholder="Alle Orte" />
        </label>
        <label>
          <span>Zustand</span>
          <input type="text" [(ngModel)]="condition" name="condition" placeholder="Alle Zustände" />
        </label>
        <label>
          <span>Preis von</span>
          <input type="number" [(ngModel)]="minPrice" name="minPrice" min="0" />
        </label>
        <label>
          <span>Preis bis</span>
          <input type="number" [(ngModel)]="maxPrice" name="maxPrice" min="0" />
        </label>
        <label>
          <span>Sortierung</span>
          <select [(ngModel)]="sort" name="sort" (ngModelChange)="applyFilters()">
            <option value="newest">Neueste zuerst</option>
            <option value="price_asc">Preis aufsteigend</option>
            <option value="price_desc">Preis absteigend</option>
          </select>
        </label>
        <button type="submit" class="action action-primary">Filtern</button>
      </form>

      @if (loading) {
        <ui-spinner label="Inserate werden geladen" />
      } @else if (error) {
        <ui-alert kind="error">Inserate konnten nicht geladen werden. Bitte versuche es erneut.</ui-alert>
      } @else if (!result || result.items.length === 0) {
        <ui-empty title="Keine Inserate gefunden">
          <p>Versuche andere Suchbegriffe oder Filter.</p>
        </ui-empty>
      } @else {
        <div class="listing-grid">
          @for (listing of result.items; track listing.id) {
            <ui-listing-card
              [image]="firstImage(listing)"
              [imageAlt]="listing.title"
              [title]="listing.title"
              [link]="['/listings', listing.id]"
              [price]="listing.price"
              [location]="listing.location"
              [condition]="listing.condition"
            >
              <app-favorite-button [listingId]="listing.id" />
            </ui-listing-card>
          }
        </div>
        <ui-pagination
          [page]="result.page"
          [pageCount]="result.totalPages"
          (pageChange)="changePage($event)"
        />
      }
    </section>
  `,
  styles: `
    .hero {
      background: var(--color-secondary);
      border: 1px solid var(--color-border);
      border-radius: var(--radius-lg);
      display: grid;
      min-height: clamp(18rem, 34vw, 26rem);
      padding: clamp(1.25rem, 6vw, 5rem);
    }

    .hero-content {
      align-self: center;
      max-width: 43rem;
    }

    h1 {
      font-size: clamp(2.15rem, 5.2vw, 4.25rem);
      letter-spacing: -0.055em;
      line-height: 1.02;
      margin: 0;
      text-wrap: balance;
    }

    .hero p {
      max-width: 37ch;
      margin-block: var(--space-4) var(--space-5);
    }

    .overview {
      padding-block: var(--space-6);
    }

    .overview-heading {
      align-items: end;
      display: flex;
      justify-content: space-between;
      margin-bottom: var(--space-4);
    }

    .overview-heading h2 {
      margin: 0;
    }

    .overview-heading > span {
      color: var(--color-muted);
    }

    .eyebrow {
      color: var(--color-muted);
      margin: 0 0 var(--space-1);
    }

    .filters {
      align-items: end;
      border: 1px solid var(--color-border);
      border-radius: var(--radius-md);
      display: grid;
      gap: var(--space-3);
      grid-template-columns: repeat(4, minmax(0, 1fr));
      margin-bottom: var(--space-5);
      padding: var(--space-4);
    }

    .filters label {
      display: grid;
      gap: var(--space-1);
    }

    .filters input,
    .filters select {
      background: var(--color-surface);
      border: 1px solid var(--color-border);
      border-radius: var(--radius-sm);
      min-height: 2.75rem;
      padding-inline: var(--space-3);
      width: 100%;
    }

    .filters .action {
      min-height: 2.75rem;
    }

    .listing-grid {
      display: grid;
      gap: var(--space-4);
      grid-template-columns: repeat(3, minmax(0, 1fr));
    }

    .empty-state {
      border: 1px dashed var(--color-border);
      border-radius: var(--radius-md);
      padding: var(--space-6);
      text-align: center;
    }

    @media (max-width: 900px) {
      .filters {
        grid-template-columns: repeat(2, minmax(0, 1fr));
      }

      .listing-grid {
        grid-template-columns: repeat(2, minmax(0, 1fr));
      }
    }

    @media (max-width: 560px) {
      .filters,
      .listing-grid {
        grid-template-columns: 1fr;
      }

      .overview-heading {
        align-items: start;
        flex-direction: column;
        gap: var(--space-2);
      }
    }
  `,
})
export class Home implements OnInit {
  private readonly searchService = inject(ListingSearchService);
  private readonly changeDetector = inject(ChangeDetectorRef);

  protected result: {
    items: ListingSearchItem[];
    page: number;
    pageSize: number;
    totalCount: number;
    totalPages: number;
  } | null = null;
  protected loading = true;
  protected error = false;

  protected query = '';
  protected category = '';
  protected location = '';
  protected condition = '';
  protected minPrice: number | undefined;
  protected maxPrice: number | undefined;
  protected sort: ListingSearchParams['sort'] = 'newest';
  protected page = 1;

  ngOnInit(): void {
    this.load();
  }

  protected load(): void {
    this.loading = true;
    this.error = false;
    this.searchService.search({
      q: this.query,
      category: this.category,
      location: this.location,
      condition: this.condition,
      minPrice: this.minPrice,
      maxPrice: this.maxPrice,
      sort: this.sort,
      page: this.page,
      pageSize: 20,
    }).subscribe({
      next: response => {
        this.result = response;
        this.loading = false;
        this.changeDetector.detectChanges();
      },
      error: () => {
        this.result = null;
        this.error = true;
        this.loading = false;
        this.changeDetector.detectChanges();
      },
    });
  }

  protected applyFilters(): void {
    this.page = 1;
    this.load();
  }

  protected changePage(page: number): void {
    this.page = page;
    this.load();
  }

  protected firstImage(listing: ListingSearchItem): string | null {
    return listing.imageUrls.length > 0 ? listing.imageUrls[0] : null;
  }
}
