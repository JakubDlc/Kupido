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
        <span class="hero-tag">DEIN MARKTPLATZ FÜR SECONDHAND</span>
        <h1>Entdecke Neues. Gib Altem ein zweites Leben.</h1>
        <p>Finde besondere Dinge in deiner Nähe oder verkaufe, was du nicht mehr brauchst.</p>
        <a class="action action-primary" routerLink="/listings/create">Inserat erstellen</a>
      </div>
    </section>
    <section class="overview" aria-labelledby="listing-heading">
      <form class="filters" (ngSubmit)="applyFilters()">
        <div class="search-bar">
          <label class="search-field">
            <span>Was suchst du?</span>
            <input type="search" [(ngModel)]="query" name="query" placeholder="Suche nach Artikeln, Marken und mehr" />
          </label>
          <button type="submit" class="action action-primary">Suchen</button>
        </div>
        <aside class="filter-panel" aria-label="Suchfilter">
          <h2>Filter</h2>
          <button type="button" class="filter-toggle action" [attr.aria-expanded]="filtersExpanded" aria-controls="filter-fields" (click)="filtersExpanded = !filtersExpanded">
            {{ filtersExpanded ? 'Filter ausblenden' : 'Filter anzeigen' }}
          </button>
          <div id="filter-fields" class="filter-fields" [class.is-expanded]="filtersExpanded">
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
          </div>
        </aside>
      </form>
      <div class="results">
        <div class="overview-heading">
          <div>
            <p class="eyebrow">Marktplatz</p>
            <h2 id="listing-heading">Aktuelle Inserate</h2>
          </div>
          <span>{{ result?.totalCount ?? 0 }} Treffer</span>
        </div>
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
      </div>
    </section>
  `,
  styles: `
    .hero { position: relative; isolation: isolate; overflow: hidden; background: linear-gradient(120deg, #5b21b6, #7c3aed 65%, #a78bfa); color: white; border-radius: var(--radius-lg); padding: clamp(1.5rem, 3vw, 2.75rem); }
    .hero::after { content: ''; position: absolute; z-index: -1; width: 380px; height: 380px; border: 50px solid #ffffff19; border-radius: 50%; right: -100px; bottom: -180px; box-shadow: 0 0 0 55px #ffffff0d; }
    .hero-content { max-width: 48rem; }
    .hero-tag { display: inline-block; font-size: .72rem; font-weight: 700; letter-spacing: .09em; margin-bottom: 1rem; }
    h1 { font-size: clamp(1.75rem, 3.5vw, 2.8rem); letter-spacing: -.045em; line-height: 1.1; margin: 0; text-wrap: balance; }
    .hero p { max-width: 45ch; margin: 1rem 0 1.5rem; color: #f5f3ff; }
    .hero .action { background: white; color: #5b21b6; }
    .hero .action:hover { background: #ede9fe; }
    .overview { display: grid; grid-template-columns: 15rem minmax(0, 1fr); align-items: start; gap: 1.5rem; padding-block: 1.5rem; }
    .filters { display: contents; }
    .search-bar { grid-column: 1 / -1; display: flex; align-items: end; gap: .75rem; padding: 1rem; background: var(--color-surface); border: 1px solid var(--color-border); border-radius: var(--radius-lg); box-shadow: var(--shadow-sm); }
    .search-field { flex: 1; min-width: 0; }
    .filter-panel { display: grid; gap: 1rem; background: var(--color-surface); border: 1px solid var(--color-border); border-radius: var(--radius-lg); padding: 1.25rem; }
    .filter-fields { display: grid; gap: 1rem; }
    .filter-toggle { display: none; }
    .filter-panel h2 { font-size: 1.1rem; margin: 0; }
    .filters label { display: grid; gap: .35rem; font-size: .875rem; font-weight: 600; min-width: 0; }
    .filters input, .filters select { width: 100%; min-height: 2.75rem; border: 1px solid var(--color-border); border-radius: var(--radius-md); padding: .55rem .75rem; color: var(--color-text); background: var(--color-background); font-weight: 400; }
    .overview-heading { display: flex; align-items: end; justify-content: space-between; gap: .5rem; margin-bottom: 1rem; }
    .overview-heading h2 { margin: 0; font-size: 1.45rem; letter-spacing: -.03em; }
    .eyebrow { color: var(--color-accent); font-weight: 600; font-size: .75rem; letter-spacing: .06em; text-transform: uppercase; margin: 0 0 .15rem; }
    .overview-heading > span { color: var(--color-muted); white-space: nowrap; font-size: .875rem; }
    .listing-grid { display: grid; grid-template-columns: repeat(3, minmax(0, 1fr)); gap: 1rem; margin-bottom: 1.5rem; }
    @media (max-width: 1050px) { .listing-grid { grid-template-columns: repeat(2, minmax(0, 1fr)); } }
    @media (max-width: 760px) {
      .overview { grid-template-columns: minmax(0, 1fr); }
      .filter-panel { grid-template-columns: minmax(0, 1fr) auto; align-items: center; padding: 1rem; }
      .filter-toggle { display: inline-flex; border-color: var(--color-border); background: var(--color-background); color: var(--color-text); font-size: .875rem; }
      .filter-fields { display: none; grid-column: 1 / -1; grid-template-columns: repeat(2, minmax(0, 1fr)); }
      .filter-fields.is-expanded { display: grid; }
    }
    @media (max-width: 520px) {
      .listing-grid { grid-template-columns: 1fr; }
      .filter-fields { grid-template-columns: 1fr; }
      .search-bar { flex-direction: column; align-items: stretch; }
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

  protected filtersExpanded = false;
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
