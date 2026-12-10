import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { ApiError, provideKupidoApi } from '../../core/api';
import { NotificationService } from '../../core/notifications';
import { AuthService } from '../auth/auth.service';
import { MessagesService } from './messages.service';

const listingId = '11111111-1111-1111-1111-111111111111';
const conversationId = '33333333-3333-3333-3333-333333333333';
const userId = '44444444-4444-4444-4444-444444444444';

/** Unsigniertes JWT mit `sub`; der Service liest nur den Payload. */
function jwt(payload: object): string {
  const encode = (value: object) => btoa(JSON.stringify(value)).replace(/=+$/, '').replace(/\+/g, '-').replace(/\//g, '_');
  return `${encode({ alg: 'none' })}.${encode(payload)}.sig`;
}

const message = { id: 'm1', conversationId, senderId: userId, content: 'Hallo', sentAt: '2026-12-10T10:00:00Z' };

describe('MessagesService', () => {
  let service: MessagesService;
  let http: HttpTestingController;
  const token = signal<string | null>(null);

  beforeEach(() => {
    token.set(jwt({ sub: userId }));
    TestBed.configureTestingModule({
      providers: [
        provideKupidoApi(),
        provideHttpClientTesting(),
        { provide: AuthService, useValue: { token, signedIn: () => Boolean(token()) } },
      ],
    });
    service = TestBed.inject(MessagesService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('REQ-MSG-01: sends a message to the seller of a listing', () => {
    let result: unknown;
    service.sendToListing(listingId, 'Hallo').subscribe(value => (result = value));

    const request = http.expectOne(`/api/listings/${listingId}/messages`);
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({ content: 'Hallo' });
    request.flush(message, { status: 201, statusText: 'Created' });

    expect(result).toEqual(message);
  });

  it('REQ-MSG-01: replies in an existing conversation', () => {
    let result: unknown;
    service.reply(conversationId, 'Passt').subscribe(value => (result = value));

    const request = http.expectOne(`/api/conversations/${conversationId}/messages`);
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({ content: 'Passt' });
    request.flush(message, { status: 201, statusText: 'Created' });

    expect(result).toEqual(message);
  });

  it('REQ-MSG-01: send errors are not shown as a global notice (the form shows its own)', () => {
    let error: unknown;
    service.sendToListing(listingId, 'Hallo').subscribe({ error: value => (error = value) });
    http.expectOne(`/api/listings/${listingId}/messages`).flush(null, { status: 500, statusText: 'Server Error' });

    expect(error).toBeInstanceOf(ApiError);
    expect(TestBed.inject(NotificationService).notices()).toHaveLength(0);
  });

  it('REQ-MSG-02: loads one page of the inbox', () => {
    const page = { items: [], page: 2, pageSize: 20, totalCount: 21 };
    let result: unknown;
    service.inbox(2).subscribe(value => (result = value));

    const request = http.expectOne('/api/conversations?page=2&pageSize=20');
    expect(request.request.method).toBe('GET');
    request.flush(page);

    expect(result).toEqual(page);
  });

  it('REQ-MSG-02: opens a conversation', () => {
    const detail = { id: conversationId, listingId, listingTitle: 'Rad', otherParticipant: { id: 'x', displayName: null }, messages: [message] };
    let result: unknown;
    service.conversation(conversationId).subscribe(value => (result = value));

    const request = http.expectOne(`/api/conversations/${conversationId}`);
    expect(request.request.method).toBe('GET');
    request.flush(detail);

    expect(result).toEqual(detail);
  });

  it('REQ-MSG-01: reads the current user id from the token and follows logout', () => {
    expect(service.currentUserId()).toBe(userId);

    token.set(null);
    expect(service.currentUserId()).toBeNull();

    token.set('not-a-jwt');
    expect(service.currentUserId()).toBeNull();
  });
});
