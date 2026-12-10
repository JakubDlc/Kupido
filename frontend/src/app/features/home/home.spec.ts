import { ComponentFixture, TestBed } from '@angular/core/testing';
import { of, throwError } from 'rxjs';
import { provideRouter } from '@angular/router';
import { Home } from './home';
import { ListingSearchService } from './listing-search.service';

describe('Home', () => {
  let fixture: ComponentFixture<Home>;
  let search: { search: ReturnType<typeof vi.fn> };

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

    TestBed.configureTestingModule({
      imports: [Home],
      providers: [
        { provide: ListingSearchService, useValue: search },
        provideRouter([]),
      ],
    });
    fixture = TestBed.createComponent(Home);
  });

  it('REQ-SRCH-09: renders listing cards and pagination', () => {
    fixture.detectChanges();

    expect(fixture.nativeElement.textContent).toContain('Fahrrad');
    expect(fixture.nativeElement.textContent).toContain('Seite 1 von 2');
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
});
