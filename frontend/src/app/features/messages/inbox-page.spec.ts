import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { signal } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ActivatedRouteSnapshot, provideRouter, Route, Router, RouterStateSnapshot, UrlTree } from '@angular/router';
import { routes } from '../../app.routes';
import { provideKupidoApi } from '../../core/api';
import { authGuard } from '../auth/auth.guard';
import { AuthService } from '../auth/auth.service';
import { InboxPage } from './inbox-page';
import { ConversationSummary } from './messages.models';
import { fakeJwt } from './testing';

function summary(id: string, overrides: Partial<ConversationSummary> = {}): ConversationSummary {
  return {
    id,
    listingId: `listing-${id}`,
    listingTitle: `Inserat ${id}`,
    otherParticipant: { id: `user-${id}`, displayName: `Person ${id}` },
    lastMessagePreview: `Vorschau ${id}`,
    lastMessageAt: '2026-12-10T10:00:00Z',
    hasUnread: false,
    ...overrides,
  };
}

describe('InboxPage', () => {
  let fixture: ComponentFixture<InboxPage>;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [InboxPage],
      providers: [
        provideKupidoApi(),
        provideHttpClientTesting(),
        provideRouter([]),
        { provide: AuthService, useValue: { token: signal(fakeJwt('me')), signedIn: () => true } },
      ],
    });
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(InboxPage);
    fixture.detectChanges();
  });

  afterEach(() => http.verify());

  const element = (): HTMLElement => fixture.nativeElement;
  const rows = (): HTMLElement[] => Array.from(element().querySelectorAll('li'));

  function flush(page: number, items: ConversationSummary[], totalCount = items.length) {
    http.expectOne(`/api/conversations?page=${page}&pageSize=20`).flush({ items, page, pageSize: 20, totalCount });
    fixture.detectChanges();
  }

  it('REQ-MSG-02: shows conversations in the order of the API with title, person, preview and time', () => {
    flush(1, [summary('b'), summary('a')]);

    expect(rows().map(row => row.querySelector('a')?.textContent?.trim())).toEqual(['Inserat b', 'Inserat a']);
    const first = rows()[0];
    expect(first.querySelector('a')?.getAttribute('href')).toBe('/messages/b');
    expect(first.textContent).toContain('Person b');
    expect(first.textContent).toContain('Vorschau b');
    expect(first.querySelector('time')?.getAttribute('datetime')).toBe('2026-12-10T10:00:00Z');
  });

  it('REQ-MSG-02: highlights conversations with unread messages', () => {
    flush(1, [summary('a', { hasUnread: true }), summary('b')]);

    expect(rows()[0].classList).toContain('unread');
    expect(rows()[0].textContent).toContain('Ungelesen');
    expect(rows()[1].classList).not.toContain('unread');
    expect(rows()[1].textContent).not.toContain('Ungelesen');
  });

  it('REQ-MSG-02: shows a neutral name when the other person has no name', () => {
    flush(1, [summary('a', { otherParticipant: { id: 'x', displayName: null } })]);

    expect(rows()[0].textContent).toContain('Unbekannter Benutzer');
  });

  it('REQ-MSG-02: loads more conversations and appends them', () => {
    flush(1, [summary('a')], 2);
    const more = element().querySelector<HTMLButtonElement>('button.load-more');
    expect(more?.textContent).toContain('Mehr laden');

    more!.click();
    flush(2, [summary('b')], 2);

    expect(rows().map(row => row.querySelector('a')?.textContent?.trim())).toEqual(['Inserat a', 'Inserat b']);
    expect(element().querySelector('button.load-more')).toBeNull();
  });

  it('REQ-MSG-02: shows a hint when there are no conversations', () => {
    flush(1, []);

    expect(element().querySelector('ui-empty')?.textContent).toContain('Noch keine Nachrichten');
  });

  it('REQ-MSG-02: shows an understandable message when the inbox cannot be loaded', () => {
    http.expectOne('/api/conversations?page=1&pageSize=20').flush(null, { status: 500, statusText: 'Server Error' });
    fixture.detectChanges();

    expect(element().querySelector('ui-alert')?.textContent).toContain('Deine Nachrichten konnten nicht geladen werden');
  });
});

describe('Route /messages', () => {
  const route = routes.find(entry => entry.path === 'messages') as Route;

  it('REQ-MSG-02: loads the inbox instead of the placeholder', async () => {
    expect(await route.loadComponent?.()).toBe(InboxPage);
  });

  it('REQ-MSG-02: sends guests to the login page', () => {
    TestBed.configureTestingModule({
      providers: [provideRouter([]), { provide: AuthService, useValue: { signedIn: () => false } }],
    });
    expect(route.canActivate).toContain(authGuard);

    const result = TestBed.runInInjectionContext(() => authGuard(
      {} as ActivatedRouteSnapshot,
      { url: '/messages' } as RouterStateSnapshot,
    )) as UrlTree;

    expect(TestBed.inject(Router).serializeUrl(result)).toBe('/login?returnUrl=%2Fmessages');
  });
});
