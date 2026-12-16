import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { Component, signal } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { of, throwError } from 'rxjs';
import { provideRouter, Router } from '@angular/router';
import { provideKupidoApi } from '../../core/api';
import { AuthService } from '../auth/auth.service';
import { Home } from './home';
import { ListingSearchService } from './listing-search.service';

@Component({ template: '' })
class Stub {}

describe('Home', () => {
  let fixture: ComponentFixture<Home>;
  let search: { search: ReturnType<typeof vi.fn> };
  const token = signal<string | null>(null);

  beforeEach(() => {
    search = {
      search: vi.fn(() => of({
        items: [{
          id: '1',
          title: 'Fahrrad',
          description: 'Stadtrad',
          price: 250,
          category: 'Sport',
          location: 'Wien',
          condition: 'Gut',
          imageUrls: [],
          createdAt: '2026-01-01T00:00:00Z',
          sellerId: 'seller',
          isSold: false,
        }],
        page: 1,
        pageSize: 20,
        totalCount: 21,
        totalPages: 2,
      })),
    };

    token.set(null);
    TestBed.configureTestingModule({
      imports: [Home],
      providers: [
        { provide: ListingSearchService, useValue: search },
        // Merken-Button auf der Karte (REQ-FAV-01) braucht Login-Zustand und API.
        provideKupidoApi(),
        provideHttpClientTesting(),
        { provide: AuthService, useValue: { token, signedIn: () => Boolean(token()) } },
        provideRouter([
          { path: '', component: Stub },
          { path: 'listings/:id', component: Stub },
          { path: 'login', component: Stub },
        ]),
      ],
    });
    fixture = TestBed.createComponent(Home);
  });

  it('REQ-SRCH-09: renders listing cards and pagination', () => {
    fixture.detectChanges();

    expect(fixture.nativeElement.textContent).toContain('Fahrrad');
    expect(fixture.nativeElement.textContent).toContain('Seite 1 von 2');
  });

  it('REQ-NF-04: shows the photo placeholder for a listing without images (demo data)', () => {
    fixture.detectChanges();

    const card: HTMLElement = fixture.nativeElement.querySelector('ui-listing-card');
    expect(card.querySelector('ui-image img')).toBeNull();
    expect(card.querySelector('ui-image')?.textContent).toContain('Kein Foto verfügbar');
  });

  it('REQ-UI-01: separates search, filters and listing results', () => {
    fixture.detectChanges();
    const root: HTMLElement = fixture.nativeElement;
    expect(root.querySelector('.search-bar input[type=search]')).not.toBeNull();
    expect(root.querySelector('aside.filter-panel')).not.toBeNull();
    expect(root.querySelector('.results .listing-grid')).not.toBeNull();
  });

  it('REQ-SRCH-09: applies combined filters and resets to page one', () => {
    fixture.detectChanges();
    const component = fixture.componentInstance as any;
    component.query = 'Fahrrad';
    component.category = 'Sport';
    component.location = 'Wien';
    component.condition = 'Gut';
    component.minPrice = 100;
    component.maxPrice = 300;
    component.applyFilters();

    expect(search.search).toHaveBeenCalledWith(expect.objectContaining({
      q: 'Fahrrad',
      category: 'Sport',
      location: 'Wien',
      condition: 'Gut',
      minPrice: 100,
      maxPrice: 300,
      page: 1,
    }));
  });

  it('REQ-SRCH-09: applies sorting', () => {
    fixture.detectChanges();
    const component = fixture.componentInstance as any;
    component.sort = 'price_asc';
    component.applyFilters();

    expect(search.search).toHaveBeenCalledWith(expect.objectContaining({ sort: 'price_asc', page: 1 }));
  });

  it('REQ-SRCH-09: changes page while preserving filters', () => {
    fixture.detectChanges();
    const component = fixture.componentInstance as any;
    component.query = 'Fahrrad';
    component.changePage(2);

    expect(search.search).toHaveBeenCalledWith(expect.objectContaining({ q: 'Fahrrad', page: 2 }));
  });

  it('REQ-SRCH-09: renders empty state', () => {
    search.search.mockReturnValueOnce(of({
      items: [],
      page: 1,
      pageSize: 20,
      totalCount: 0,
      totalPages: 0,
    }));
    fixture.detectChanges();
    expect(fixture.nativeElement.textContent).toContain('Keine Inserate gefunden');
  });

  it('REQ-SRCH-10: renders the shared empty state for a successful empty response', () => {
    search.search.mockReturnValueOnce(of({
      items: [],
      page: 1,
      pageSize: 20,
      totalCount: 0,
      totalPages: 0,
    }));
    fixture.detectChanges();

    const empty = fixture.nativeElement.querySelector('ui-empty');
    expect(empty).not.toBeNull();
    expect(empty.textContent).toContain('Keine Inserate gefunden');
    expect(empty.textContent).toContain('Versuche andere Suchbegriffe oder Filter');
  });

  it('REQ-SRCH-09: renders error state', () => {
    search.search.mockReturnValueOnce(throwError(() => new Error('failed')));
    fixture.detectChanges();
    expect(fixture.nativeElement.textContent).toContain('Inserate konnten nicht geladen werden');
  });

  describe('Merken-Button auf der Karte', () => {
    let http: HttpTestingController;
    const card = (): HTMLElement => fixture.nativeElement.querySelector('ui-listing-card');
    const button = (): HTMLButtonElement => card().querySelector('app-favorite-button button')!;
    const titleLink = (): HTMLAnchorElement => card().querySelector('h2 a')!;

    async function render(signedIn: boolean, favorites: string[] = []) {
      token.set(signedIn ? 'jwt' : null);
      http = TestBed.inject(HttpTestingController);
      await TestBed.inject(Router).navigateByUrl('/');
      fixture.detectChanges();
      if (signedIn) {
        http.expectOne('/api/favorites?page=1&pageSize=100').flush({
          items: favorites.map(listingId => ({ listingId, title: 'Fahrrad', price: 250, thumbnailUrl: null, favoritedAt: '' })),
          page: 1, pageSize: 100, totalCount: favorites.length,
        });
        fixture.detectChanges();
      }
    }

    afterEach(() => http.verify());

    it('REQ-FAV-01: marks a listing from its card without opening the detail page', async () => {
      await render(true);
      expect(button().getAttribute('aria-pressed')).toBe('false');

      button().click();
      const request = http.expectOne('/api/favorites/1');
      expect(request.request.method).toBe('PUT');
      request.flush(null, { status: 204, statusText: 'No Content' });
      fixture.detectChanges();
      await fixture.whenStable();

      expect(button().getAttribute('aria-pressed')).toBe('true');
      expect(TestBed.inject(Router).url).toBe('/');
    });

    it('REQ-FAV-01: removes a favorite from its card without opening the detail page', async () => {
      await render(true, ['1']);
      expect(button().getAttribute('aria-pressed')).toBe('true');

      button().click();
      const request = http.expectOne('/api/favorites/1');
      expect(request.request.method).toBe('DELETE');
      request.flush(null, { status: 204, statusText: 'No Content' });
      fixture.detectChanges();
      await fixture.whenStable();

      expect(button().getAttribute('aria-pressed')).toBe('false');
      expect(TestBed.inject(Router).url).toBe('/');
    });

    it('REQ-FAV-01: opens the detail page when the card title is clicked', async () => {
      await render(false);
      expect(titleLink().textContent?.trim()).toBe('Fahrrad');
      expect(titleLink().getAttribute('href')).toBe('/listings/1');

      titleLink().click();
      await fixture.whenStable();

      expect(TestBed.inject(Router).url).toBe('/listings/1');
    });

    it('REQ-FAV-01: sends guests to the login page from the card', async () => {
      await render(false);
      const router = TestBed.inject(Router);
      const navigate = vi.spyOn(router, 'navigate').mockResolvedValue(true);

      button().click();

      expect(navigate).toHaveBeenCalledWith(['/login'], { queryParams: { returnUrl: '/' } });
      http.expectNone(() => true);
    });

    it('REQ-FAV-01: title link and button are separate, non-nested keyboard targets', async () => {
      await render(false);
      const link = titleLink();
      const favorite = button();

      expect(link.hasAttribute('href')).toBe(true);
      expect(favorite.tagName).toBe('BUTTON');
      expect(favorite.closest('a')).toBeNull();
      expect(link.contains(favorite)).toBe(false);
      expect(card().closest('a')).toBeNull();
      expect(link.tabIndex).toBe(0);
      expect(favorite.tabIndex).toBe(0);
      expect(link.compareDocumentPosition(favorite) & Node.DOCUMENT_POSITION_FOLLOWING).toBeTruthy();
    });
  });
});
