import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { signal } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { provideKupidoApi } from '../../core/api';
import { NotificationService } from '../../core/notifications';
import { AuthService } from '../auth/auth.service';
import { FavoriteButton } from './favorite-button';

const id = '11111111-1111-1111-1111-111111111111';

describe('FavoriteButton', () => {
  let fixture: ComponentFixture<FavoriteButton>;
  let http: HttpTestingController;
  const token = signal<string | null>('jwt');

  function create(signedIn: boolean, favorites: string[] = []) {
    token.set(signedIn ? 'jwt' : null);
    TestBed.configureTestingModule({
      imports: [FavoriteButton],
      providers: [
        provideKupidoApi(),
        provideHttpClientTesting(),
        provideRouter([]),
        { provide: AuthService, useValue: { token, signedIn: () => Boolean(token()) } },
      ],
    });
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(FavoriteButton);
    fixture.componentRef.setInput('listingId', id);
    fixture.detectChanges();
    if (signedIn) {
      http.expectOne('/api/favorites?page=1&pageSize=100').flush({
        items: favorites.map(listingId => ({ listingId, title: 'Rad', price: 1, thumbnailUrl: null, favoritedAt: '' })),
        page: 1, pageSize: 100, totalCount: favorites.length,
      });
      fixture.detectChanges();
    }
  }

  const button = (): HTMLButtonElement => fixture.nativeElement.querySelector('button');

  afterEach(() => http.verify());

  it('REQ-FAV-01: marks a listing that is not yet a favorite', () => {
    create(true);
    expect(button().getAttribute('aria-pressed')).toBe('false');
    expect(button().textContent).toContain('Merken');

    button().click();
    const request = http.expectOne(`/api/favorites/${id}`);
    expect(request.request.method).toBe('PUT');
    request.flush(null, { status: 204, statusText: 'No Content' });
    fixture.detectChanges();

    expect(button().getAttribute('aria-pressed')).toBe('true');
    expect(button().textContent).toContain('Gemerkt');
  });

  it('REQ-FAV-01: removes a listing that is a favorite', () => {
    create(true, [id]);
    expect(button().getAttribute('aria-pressed')).toBe('true');

    button().click();
    const request = http.expectOne(`/api/favorites/${id}`);
    expect(request.request.method).toBe('DELETE');
    request.flush(null, { status: 204, statusText: 'No Content' });
    fixture.detectChanges();

    expect(button().getAttribute('aria-pressed')).toBe('false');
  });

  it('REQ-FAV-01: sends guests to the login page', () => {
    create(false);
    const router = TestBed.inject(Router);
    const navigate = vi.spyOn(router, 'navigate').mockResolvedValue(true);

    button().click();

    expect(navigate).toHaveBeenCalledWith(['/login'], { queryParams: { returnUrl: router.url } });
    http.expectNone(() => true);
  });

  it('REQ-FAV-01: shows a message and keeps the previous state when the API fails', () => {
    create(true);

    button().click();
    http.expectOne(`/api/favorites/${id}`).flush(null, { status: 500, statusText: 'Server Error' });
    fixture.detectChanges();

    expect(button().getAttribute('aria-pressed')).toBe('false');
    expect(TestBed.inject(NotificationService).notices().map(n => n.message))
      .toContain('Das Inserat konnte nicht gemerkt werden. Bitte versuche es erneut.');
  });

  it('REQ-FAV-01: keeps the focus on the button while and after toggling', () => {
    create(true);
    document.body.appendChild(fixture.nativeElement);
    button().focus();

    button().click();
    fixture.detectChanges();
    expect(button().getAttribute('aria-busy')).toBe('true');
    // Browser nehmen einem deaktivierten Button den Fokus, jsdom nicht: deshalb disabled direkt prüfen.
    expect(button().disabled).toBe(false);
    expect(document.activeElement).toBe(button());

    http.expectOne(`/api/favorites/${id}`).flush(null, { status: 204, statusText: 'No Content' });
    fixture.detectChanges();
    expect(button().getAttribute('aria-pressed')).toBe('true');
    expect(document.activeElement).toBe(button());
  });

  it('REQ-FAV-01: a click while loading does not send a second request', () => {
    create(true);

    button().click();
    fixture.detectChanges();
    button().click();
    fixture.detectChanges();

    const request = http.expectOne(`/api/favorites/${id}`);
    expect(request.request.method).toBe('PUT');
    request.flush(null, { status: 204, statusText: 'No Content' });
    fixture.detectChanges();
    expect(button().getAttribute('aria-pressed')).toBe('true');
  });
});
