import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { signal } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { provideKupidoApi } from '../../core/api';
import { AuthService } from '../auth/auth.service';
import { ContactSellerForm } from './contact-seller-form';
import { fakeJwt, typeInto } from './testing';

const listingId = '11111111-1111-1111-1111-111111111111';
const sellerId = '22222222-2222-2222-2222-222222222222';
const buyerId = '44444444-4444-4444-4444-444444444444';
const conversationId = '33333333-3333-3333-3333-333333333333';

describe('ContactSellerForm', () => {
  let fixture: ComponentFixture<ContactSellerForm>;
  let http: HttpTestingController;
  const token = signal<string | null>(null);

  function create(user: string | null) {
    token.set(user ? fakeJwt(user) : null);
    TestBed.configureTestingModule({
      imports: [ContactSellerForm],
      providers: [
        provideKupidoApi(),
        provideHttpClientTesting(),
        provideRouter([]),
        { provide: AuthService, useValue: { token, signedIn: () => Boolean(token()) } },
      ],
    });
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(ContactSellerForm);
    fixture.componentRef.setInput('listingId', listingId);
    fixture.componentRef.setInput('sellerId', sellerId);
    fixture.detectChanges();
  }

  const element = (): HTMLElement => fixture.nativeElement;
  const textarea = (): HTMLTextAreaElement => element().querySelector('textarea')!;
  const submit = (): HTMLButtonElement => element().querySelector('button[type=submit]')!;

  function send(text: string) {
    typeInto(textarea(), text);
    fixture.detectChanges();
    submit().click();
    fixture.detectChanges();
  }

  afterEach(() => http.verify());

  it('REQ-MSG-01: sends the message and opens the conversation', () => {
    create(buyerId);
    const navigate = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);

    send('Ist das Rad noch zu haben?');
    const request = http.expectOne(`/api/listings/${listingId}/messages`);
    expect(request.request.body).toEqual({ content: 'Ist das Rad noch zu haben?' });
    request.flush(
      { id: 'm1', conversationId, senderId: buyerId, content: 'Ist das Rad noch zu haben?', sentAt: '2026-12-10T10:00:00Z' },
      { status: 201, statusText: 'Created' },
    );

    expect(navigate).toHaveBeenCalledWith(['/messages', conversationId]);
  });

  it('REQ-MSG-01: does not send an empty message and asks for text', () => {
    create(buyerId);

    send('   ');

    http.expectNone(() => true);
    expect(element().textContent).toContain('Bitte gib eine Nachricht ein.');
    expect(textarea().getAttribute('aria-invalid')).toBe('true');
  });

  it('REQ-MSG-01: counts characters up to the 2000 character limit', () => {
    create(buyerId);
    expect(element().textContent).toContain('0 / 2000');
    expect(textarea().maxLength).toBe(2000);

    typeInto(textarea(), 'Hallo');
    fixture.detectChanges();
    expect(element().textContent).toContain('5 / 2000');
  });

  it('REQ-MSG-01: does not send more than 2000 characters', () => {
    create(buyerId);

    send('x'.repeat(2001));

    http.expectNone(() => true);
    expect(element().textContent).toContain('höchstens 2000 Zeichen');
  });

  it('REQ-MSG-01: shows no form to the seller of the listing', () => {
    create(sellerId);

    expect(textarea()).toBeNull();
    expect(element().textContent?.trim()).toBe('');
  });

  it('REQ-MSG-01: shows guests a hint with a login link instead of the form', () => {
    create(null);

    expect(textarea()).toBeNull();
    expect(element().textContent).toContain('Melde dich an');
    const link = element().querySelector<HTMLAnchorElement>('a[href^="/login"]');
    expect(link).not.toBeNull();
    expect(link!.getAttribute('href')).toContain('returnUrl=');
  });

  it('REQ-MSG-01: shows an understandable error and keeps the text when sending fails', () => {
    create(buyerId);
    const navigate = vi.spyOn(TestBed.inject(Router), 'navigate');

    send('Noch da?');
    http.expectOne(`/api/listings/${listingId}/messages`).flush(null, { status: 500, statusText: 'Server Error' });
    fixture.detectChanges();

    expect(element().querySelector('ui-alert')?.textContent).toContain('Die Nachricht konnte nicht gesendet werden');
    expect(textarea().value).toBe('Noch da?');
    expect(navigate).not.toHaveBeenCalled();
  });
});
