import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { provideKupidoApi } from '../../core/api';
import { AuthService } from '../auth/auth.service';
import { MessagesService } from './messages.service';
import { fakeJwt } from './testing';
import { UnreadCountService } from './unread-count.service';

const conversationId = '33333333-3333-3333-3333-333333333333';
const url = '/api/conversations/unread-count';

describe('UnreadCountService', () => {
  const token = signal<string | null>(null);
  let http: HttpTestingController;
  let service: UnreadCountService;

  function setup(signedIn: boolean): void {
    token.set(signedIn ? fakeJwt('44444444-4444-4444-4444-444444444444') : null);
    TestBed.configureTestingModule({
      providers: [
        provideRouter([{ path: '**', children: [] }]),
        provideKupidoApi(),
        provideHttpClientTesting(),
        { provide: AuthService, useValue: { token, signedIn: () => Boolean(token()) } },
      ],
    });
    http = TestBed.inject(HttpTestingController);
    service = TestBed.inject(UnreadCountService);
  }

  afterEach(() => http.verify());

  it('REQ-MSG-03: loads the number of unread conversations when started for a signed-in user', () => {
    setup(true);

    service.start();
    TestBed.tick();
    http.expectOne(url).flush({ count: 3 });

    expect(service.count()).toBe(3);
  });

  it('REQ-MSG-03: never asks the API for guests and reports 0', () => {
    setup(false);

    service.start();
    TestBed.tick();
    service.refresh();

    http.expectNone(url);
    expect(service.count()).toBe(0);
  });

  it('REQ-MSG-03: refreshes after a conversation was opened', () => {
    setup(true);
    service.start();
    TestBed.tick();
    http.expectOne(url).flush({ count: 1 });

    TestBed.inject(MessagesService).conversation(conversationId).subscribe();
    http.expectOne(`/api/conversations/${conversationId}`).flush({
      id: conversationId, listingId: 'l', listingTitle: 'Fahrrad',
      otherParticipant: { id: 'p', displayName: null }, messages: [],
    });
    http.expectOne(url).flush({ count: 0 });

    expect(service.count()).toBe(0);
  });

  it('REQ-MSG-03: refreshes after navigating and drops to 0 after logout', async () => {
    setup(true);
    service.start();
    TestBed.tick();
    http.expectOne(url).flush({ count: 1 });

    await TestBed.inject(Router).navigateByUrl('/messages');
    http.expectOne(url).flush({ count: 2 });
    expect(service.count()).toBe(2);

    token.set(null);
    TestBed.tick();
    expect(service.count()).toBe(0);
  });

  it('REQ-MSG-03: keeps the last value silently when the API fails', () => {
    setup(true);
    service.start();
    TestBed.tick();
    http.expectOne(url).flush({ count: 2 });

    service.refresh();
    http.expectOne(url).flush(null, { status: 500, statusText: 'Server Error' });

    expect(service.count()).toBe(2);
  });
});
