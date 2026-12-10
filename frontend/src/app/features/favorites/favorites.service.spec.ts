import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideKupidoApi } from '../../core/api';
import { NotificationService } from '../../core/notifications';
import { AuthService } from '../auth/auth.service';
import { FavoritesService } from './favorites.service';

const a = '11111111-1111-1111-1111-111111111111';
const b = '22222222-2222-2222-2222-222222222222';

function item(listingId: string) {
  return { listingId, title: 'Rad', price: 10, thumbnailUrl: null, favoritedAt: '2026-12-10T10:00:00+00:00' };
}

describe('FavoritesService', () => {
  let service: FavoritesService;
  let http: HttpTestingController;
  let notifications: NotificationService;
  const token = signal<string | null>('jwt');

  beforeEach(() => {
    token.set('jwt');
    TestBed.configureTestingModule({
      providers: [
        provideKupidoApi(),
        provideHttpClientTesting(),
        { provide: AuthService, useValue: { token, signedIn: () => Boolean(token()) } },
      ],
    });
    service = TestBed.inject(FavoritesService);
    http = TestBed.inject(HttpTestingController);
    notifications = TestBed.inject(NotificationService);
  });

  afterEach(() => http.verify());

  function loadIds(...ids: string[]) {
    service.ensureLoaded();
    http.expectOne('/api/favorites?page=1&pageSize=100')
      .flush({ items: ids.map(item), page: 1, pageSize: 100, totalCount: ids.length });
  }

  it('REQ-FAV-01: loads the ids of all favorites page by page (pageSize 100)', () => {
    service.ensureLoaded();
    const first = http.expectOne('/api/favorites?page=1&pageSize=100');
    first.flush({ items: [item(a)], page: 1, pageSize: 100, totalCount: 101 });
    const second = http.expectOne('/api/favorites?page=2&pageSize=100');
    second.flush({ items: [item(b)], page: 2, pageSize: 100, totalCount: 101 });

    expect(service.loaded()).toBe(true);
    expect(service.isFavorite(a)).toBe(true);
    expect(service.isFavorite(b)).toBe(true);

    service.ensureLoaded();
    http.expectNone('/api/favorites?page=1&pageSize=100');
  });

  it('REQ-FAV-01: does not load anything for guests', () => {
    token.set(null);
    service.ensureLoaded();
    http.expectNone(() => true);
    expect(service.isFavorite(a)).toBe(false);
  });

  it('REQ-FAV-01: forgets the favorites after logout and reloads for the next login', () => {
    service.ensureLoaded();
    http.expectOne('/api/favorites?page=1&pageSize=100').flush({ items: [item(a)], page: 1, pageSize: 100, totalCount: 1 });
    token.set(null);
    expect(service.isFavorite(a)).toBe(false);

    token.set('other-jwt');
    service.ensureLoaded();
    http.expectOne('/api/favorites?page=1&pageSize=100').flush({ items: [], page: 1, pageSize: 100, totalCount: 0 });
    expect(service.isFavorite(a)).toBe(false);
  });

  it('REQ-FAV-01: adds a favorite with PUT', () => {
    loadIds();
    let done = false;
    service.add(a).subscribe(() => done = true);
    expect(service.isFavorite(a)).toBe(true);
    const request = http.expectOne(`/api/favorites/${a}`);
    expect(request.request.method).toBe('PUT');
    request.flush(null, { status: 204, statusText: 'No Content' });
    expect(done).toBe(true);
    expect(service.isFavorite(a)).toBe(true);
  });

  it('REQ-FAV-01: removes a favorite with DELETE', () => {
    loadIds(a, b);

    service.remove(a).subscribe();
    expect(service.isFavorite(a)).toBe(false);
    http.expectOne({ method: 'DELETE', url: `/api/favorites/${a}` }).flush(null, { status: 204, statusText: 'No Content' });
    expect(service.isFavorite(a)).toBe(false);
    expect(service.isFavorite(b)).toBe(true);
  });

  it('REQ-FAV-01: rolls back and shows an understandable message when adding fails', () => {
    loadIds();
    let failed = false;
    service.add(a).subscribe({ error: () => failed = true });
    http.expectOne(`/api/favorites/${a}`).flush({ detail: 'intern' }, { status: 500, statusText: 'Server Error' });

    expect(failed).toBe(true);
    expect(service.isFavorite(a)).toBe(false);
    expect(notifications.notices().map(n => n.message)).toEqual([
      'Das Inserat konnte nicht gemerkt werden. Bitte versuche es erneut.',
    ]);
  });

  it('REQ-FAV-01: rolls back and shows an understandable message when removing fails', () => {
    loadIds(a);

    let failed = false;
    service.remove(a).subscribe({ error: () => failed = true });
    http.expectOne({ method: 'DELETE', url: `/api/favorites/${a}` }).flush(null, { status: 0, statusText: 'Unknown Error' });

    expect(failed).toBe(true);
    expect(service.isFavorite(a)).toBe(true);
    expect(notifications.notices().map(n => n.message)).toEqual([
      'Das Inserat konnte nicht aus der Merkliste entfernt werden. Bitte versuche es erneut.',
    ]);
  });

  it('REQ-FAV-01: loads one page of the favorites list', () => {
    let total = 0;
    service.getPage(2).subscribe(page => total = page.totalCount);
    http.expectOne('/api/favorites?page=2&pageSize=20').flush({ items: [item(a)], page: 2, pageSize: 20, totalCount: 21 });
    expect(total).toBe(21);
  });
});
