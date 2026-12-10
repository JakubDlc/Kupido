import { TestBed } from '@angular/core/testing';
import { ActivatedRouteSnapshot, provideRouter, Route, Router, RouterStateSnapshot, UrlTree } from '@angular/router';
import { Observable, of, throwError } from 'rxjs';
import { routes } from '../../app.routes';
import { authGuard } from '../auth/auth.guard';
import { AuthService } from '../auth/auth.service';
import { FavoritePage, FavoriteItem } from './favorites.models';
import { FavoritesPage } from './favorites-page';
import { FavoritesService } from './favorites.service';

function item(n: number): FavoriteItem {
  return {
    listingId: `0000000${n}-0000-0000-0000-000000000000`,
    title: `Inserat ${n}`,
    price: n * 10,
    thumbnailUrl: null,
    favoritedAt: '2026-12-10T10:00:00+00:00',
  };
}

function page(items: FavoriteItem[], number = 1, totalCount = items.length): FavoritePage {
  return { items, page: number, pageSize: 20, totalCount };
}

describe('FavoritesPage', () => {
  function create(service: Partial<Record<keyof FavoritesService, unknown>>) {
    TestBed.configureTestingModule({
      imports: [FavoritesPage],
      providers: [provideRouter([]), { provide: FavoritesService, useValue: service }],
    });
    const fixture = TestBed.createComponent(FavoritesPage);
    fixture.detectChanges();
    return fixture;
  }

  it('REQ-FAV-01: lists the favorites with a link to the detail page', () => {
    const fixture = create({ getPage: () => of(page([item(1), item(2)])) });
    const links: HTMLAnchorElement[] = Array.from(fixture.nativeElement.querySelectorAll('li a'));

    expect(links.map(link => link.textContent?.trim())).toEqual(['Inserat 1', 'Inserat 2']);
    expect(links[0].getAttribute('href')).toBe(`/listings/${item(1).listingId}`);
    expect(fixture.nativeElement.textContent).toContain('€');
  });

  it('REQ-FAV-01: removes a favorite from the list', () => {
    let stored = [item(1), item(2)];
    const remove = vi.fn((id: string) => {
      stored = stored.filter(entry => entry.listingId !== id);
      return of(undefined);
    });
    const fixture = create({ getPage: () => of(page(stored)), remove });

    const buttons: HTMLButtonElement[] = Array.from(fixture.nativeElement.querySelectorAll('li button'));
    buttons[0].click();
    fixture.detectChanges();

    expect(remove).toHaveBeenCalledWith(item(1).listingId);
    expect(fixture.nativeElement.textContent).not.toContain('Inserat 1');
    expect(fixture.nativeElement.textContent).toContain('Inserat 2');
  });

  it('REQ-FAV-01: keeps the entry when removing fails', () => {
    const fixture = create({
      getPage: () => of(page([item(1)])),
      remove: () => throwError(() => new Error('failed')),
    });

    fixture.nativeElement.querySelector('li button').click();
    fixture.detectChanges();

    expect(fixture.nativeElement.textContent).toContain('Inserat 1');
  });

  it('REQ-FAV-01: goes back one page when the last entry of a page is removed', () => {
    let removed = false;
    const getPage = vi.fn((number: number): Observable<FavoritePage> => number === 2
      ? of(page(removed ? [] : [item(21)], 2, removed ? 20 : 21))
      : of(page([item(1)], 1, removed ? 20 : 21)));
    const remove = () => {
      removed = true;
      return of(undefined);
    };
    const fixture = create({ getPage, remove });

    fixture.nativeElement.querySelector('button[aria-label="Nächste Seite"]').click();
    fixture.detectChanges();
    expect(fixture.nativeElement.textContent).toContain('Inserat 21');
    fixture.nativeElement.querySelector('li button').click();
    fixture.detectChanges();

    expect(getPage.mock.calls.map(call => call[0])).toEqual([1, 2, 2, 1]);
    expect(fixture.nativeElement.textContent).toContain('Inserat 1');
  });

  it('REQ-FAV-01: shows pagination when there are more than 20 favorites', () => {
    const fixture = create({ getPage: () => of(page([item(1)], 1, 21)) });

    expect(fixture.nativeElement.textContent).toContain('Seite 1 von 2');
  });

  it('REQ-FAV-01: shows a hint when the list is empty', () => {
    const fixture = create({ getPage: () => of(page([])) });

    expect(fixture.nativeElement.textContent).toContain('Deine Merkliste ist leer');
  });

  it('REQ-UI-02: shows an understandable message when the list cannot be loaded', () => {
    const fixture = create({ getPage: () => throwError(() => new Error('failed')) });

    expect(fixture.nativeElement.querySelector('ui-alert')?.textContent).toContain('Merkliste konnte nicht geladen werden');
  });
});

describe('Route /favorites', () => {
  const route = routes.find(entry => entry.path === 'favorites') as Route;

  it('REQ-FAV-01: loads the favorites page instead of the placeholder', async () => {
    expect(await route.loadComponent?.()).toBe(FavoritesPage);
  });

  it('REQ-FAV-01: sends guests to the login page', () => {
    TestBed.configureTestingModule({
      providers: [provideRouter([]), { provide: AuthService, useValue: { signedIn: () => false } }],
    });
    expect(route.canActivate).toContain(authGuard);

    const result = TestBed.runInInjectionContext(() => authGuard(
      {} as ActivatedRouteSnapshot,
      { url: '/favorites' } as RouterStateSnapshot,
    )) as UrlTree;

    expect(TestBed.inject(Router).serializeUrl(result)).toBe('/login?returnUrl=%2Ffavorites');
  });
});
