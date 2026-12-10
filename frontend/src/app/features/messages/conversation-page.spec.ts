import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { signal } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ActivatedRouteSnapshot, provideRouter, Route, Router, RouterStateSnapshot, UrlTree } from '@angular/router';
import { routes } from '../../app.routes';
import { provideKupidoApi } from '../../core/api';
import { authGuard } from '../auth/auth.guard';
import { AuthService } from '../auth/auth.service';
import { ConversationPage } from './conversation-page';
import { ConversationDetail, Message } from './messages.models';
import { fakeJwt, typeInto } from './testing';

const me = '44444444-4444-4444-4444-444444444444';
const other = '22222222-2222-2222-2222-222222222222';
const id = '33333333-3333-3333-3333-333333333333';

function msg(n: number, senderId: string): Message {
  return { id: `m${n}`, conversationId: id, senderId, content: `Nachricht ${n}`, sentAt: `2026-12-10T10:0${n}:00Z` };
}

const detail: ConversationDetail = {
  id,
  listingId: '11111111-1111-1111-1111-111111111111',
  listingTitle: 'Fahrrad',
  otherParticipant: { id: other, displayName: 'Anna Muster' },
  messages: [msg(1, me), msg(2, other), msg(3, me)],
};

describe('ConversationPage', () => {
  let fixture: ComponentFixture<ConversationPage>;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [ConversationPage],
      providers: [
        provideKupidoApi(),
        provideHttpClientTesting(),
        provideRouter([]),
        { provide: AuthService, useValue: { token: signal(fakeJwt(me)), signedIn: () => true } },
      ],
    });
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(ConversationPage);
    fixture.componentRef.setInput('id', id);
    fixture.detectChanges();
  });

  afterEach(() => http.verify());

  const element = (): HTMLElement => fixture.nativeElement;
  const bubbles = (): HTMLElement[] => Array.from(element().querySelectorAll('li.message'));
  const textarea = (): HTMLTextAreaElement => element().querySelector('textarea')!;

  function open(body: ConversationDetail = detail) {
    http.expectOne(`/api/conversations/${id}`).flush(body);
    fixture.detectChanges();
  }

  function reply(text: string) {
    typeInto(textarea(), text);
    fixture.detectChanges();
    element().querySelector<HTMLButtonElement>('button[type=submit]')!.click();
    fixture.detectChanges();
  }

  it('REQ-MSG-02: shows the messages in chronological order with listing and person', () => {
    open();

    expect(bubbles().map(b => b.querySelector('.content')?.textContent?.trim()))
      .toEqual(['Nachricht 1', 'Nachricht 2', 'Nachricht 3']);
    expect(element().querySelector('h1')?.textContent).toContain('Fahrrad');
    expect(element().querySelector(`a[href="/listings/${detail.listingId}"]`)).not.toBeNull();
    expect(element().textContent).toContain('Anna Muster');
    expect(bubbles()[0].querySelector('time')?.getAttribute('datetime')).toBe('2026-12-10T10:01:00Z');
  });

  it('REQ-MSG-02: distinguishes own messages from messages of the other person', () => {
    open();

    const [first, second] = bubbles();
    expect(first.classList).toContain('own');
    expect(first.textContent).toContain('Du');
    expect(second.classList).not.toContain('own');
    expect(second.textContent).toContain('Anna Muster');
  });

  it('REQ-MSG-01: appends a reply as own message at the end of the conversation', () => {
    open();

    reply('Passt, ich nehme es.');
    const request = http.expectOne(`/api/conversations/${id}/messages`);
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({ content: 'Passt, ich nehme es.' });
    request.flush(
      { id: 'm4', conversationId: id, senderId: me, content: 'Passt, ich nehme es.', sentAt: '2026-12-10T10:04:00Z' },
      { status: 201, statusText: 'Created' },
    );
    fixture.detectChanges();

    const last = bubbles().at(-1)!;
    expect(bubbles()).toHaveLength(4);
    expect(last.classList).toContain('own');
    expect(last.textContent).toContain('Passt, ich nehme es.');
    expect(textarea().value).toBe('');
  });

  it('REQ-MSG-01: keeps the reply and shows an understandable error when sending fails', () => {
    open();

    reply('Noch da?');
    http.expectOne(`/api/conversations/${id}/messages`).flush(null, { status: 500, statusText: 'Server Error' });
    fixture.detectChanges();

    expect(element().querySelector('form ui-alert')?.textContent).toContain('Die Nachricht konnte nicht gesendet werden');
    expect(textarea().value).toBe('Noch da?');
    expect(bubbles()).toHaveLength(3);
  });

  it('REQ-MSG-01: does not send an empty reply', () => {
    open();

    reply('  ');

    http.expectNone(`/api/conversations/${id}/messages`);
    expect(element().textContent).toContain('Bitte gib eine Nachricht ein.');
  });

  it('REQ-MSG-02: shows an understandable message for a conversation of other people (403)', () => {
    http.expectOne(`/api/conversations/${id}`).flush(
      { title: 'Keine Teilnahme an dieser Konversation.' }, { status: 403, statusText: 'Forbidden' });
    fixture.detectChanges();

    expect(element().querySelector('ui-alert')?.textContent).toContain('nicht beteiligt');
    expect(bubbles()).toHaveLength(0);
    expect(textarea()).toBeNull();
  });

  it('REQ-MSG-02: shows an understandable message for an unknown conversation (404)', () => {
    http.expectOne(`/api/conversations/${id}`).flush(
      { title: 'Konversation nicht gefunden.' }, { status: 404, statusText: 'Not Found' });
    fixture.detectChanges();

    expect(element().querySelector('ui-alert')?.textContent).toContain('Diese Konversation gibt es nicht');
    expect(textarea()).toBeNull();
    expect(element().querySelector('a[href="/messages"]')).not.toBeNull();
  });
});

describe('Route /messages/:id', () => {
  const route = routes.find(entry => entry.path === 'messages/:id') as Route;

  it('REQ-MSG-02: loads the conversation page instead of the placeholder', async () => {
    expect(await route.loadComponent?.()).toBe(ConversationPage);
  });

  it('REQ-MSG-02: sends guests to the login page', () => {
    TestBed.configureTestingModule({
      providers: [provideRouter([]), { provide: AuthService, useValue: { signedIn: () => false } }],
    });
    expect(route.canActivate).toContain(authGuard);

    const result = TestBed.runInInjectionContext(() => authGuard(
      {} as ActivatedRouteSnapshot,
      { url: `/messages/${id}` } as RouterStateSnapshot,
    )) as UrlTree;

    expect(TestBed.inject(Router).serializeUrl(result)).toBe(`/login?returnUrl=%2Fmessages%2F${id}`);
  });
});
