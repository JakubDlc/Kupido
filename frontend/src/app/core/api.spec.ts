import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';
import { API_BASE_URL, ApiClient, ApiError, provideKupidoApi } from './api';
import { NotificationOutlet, NotificationService } from './notifications';

describe('Kupido REST', () => {
  let api: ApiClient;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [NotificationOutlet],
      providers: [provideKupidoApi(), provideHttpClientTesting(), { provide: API_BASE_URL, useValue: '/custom/' }],
    });
    api = TestBed.inject(ApiClient);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('REQ-NF-01: sends all methods, query arrays, JSON and FormData to the configured REST base', () => {
    const form = new FormData();
    form.set('photo', new Blob(['example']), 'photo.txt');
    api.get('listings', { page: 1, category: ['rad', 'sport'] }).subscribe((value) => expect(value).toEqual([]));
    http.expectOne('/custom/listings?page=1&category=rad&category=sport').flush([]);
    api.post('/listings', form).subscribe();
    const upload = http.expectOne({ method: 'POST', url: '/custom/listings' });
    expect(upload.request.body).toBe(form);
    expect(upload.request.headers.has('Content-Type')).toBe(false);
    upload.flush(null);
    const data = { title: 'Fahrrad' };
    api.put('listings/1', data).subscribe();
    const put = http.expectOne({ method: 'PUT', url: '/custom/listings/1' });
    expect(put.request.body).toEqual(data);
    expect(put.request.headers.get('Content-Type')).toBe('application/json');
    put.flush(null);
    api.patch('listings/1', data).subscribe();
    const patch = http.expectOne({ method: 'PATCH', url: '/custom/listings/1' });
    expect(patch.request.body).toEqual(data);
    patch.flush(null);
    api.delete('listings/1').subscribe();
    http.expectOne({ method: 'DELETE', url: '/custom/listings/1' }).flush(null);
  });

  const messages = [
    [400, 'Bitte überprüfe deine Eingaben.'],
    [401, 'Du musst angemeldet sein, um diese Aktion auszuführen.'],
    [403, 'Du hast keine Berechtigung für diese Aktion.'],
    [404, 'Der angeforderte Inhalt wurde nicht gefunden.'],
    [409, 'Die Aktion konnte aufgrund eines Konflikts nicht ausgeführt werden.'],
    [422, 'Bitte überprüfe deine Eingaben.'],
    [429, 'Zu viele Anfragen. Bitte versuche es in Kürze erneut.'],
    [500, 'Ein unerwarteter Fehler ist aufgetreten. Bitte versuche es später erneut.'],
  ] as const;

  it.each(messages)('REQ-UI-02: HTTP %i renders a safe German error', (status, message) => {
    const view = TestBed.createComponent(NotificationOutlet);
    api.get('listings').subscribe({ error: (error: ApiError) => expect(error.message).toBe(message) });
    http.expectOne('/custom/listings').flush({ detail: 'stacktrace confidential' }, { status, statusText: 'Error' });
    view.detectChanges();
    const alert: HTMLElement = view.nativeElement.querySelector('[role=alert]');
    expect(alert.textContent).toContain(message);
    expect(alert.textContent).not.toContain('stacktrace confidential');
  });

  it('REQ-UI-02: network errors are readable and duplicate notices appear once', () => {
    const view = TestBed.createComponent(NotificationOutlet);
    for (let attempt = 0; attempt < 2; attempt++) {
      api.get('listings').subscribe({ error: () => undefined });
      http.expectOne('/custom/listings').error(new ProgressEvent('error'));
    }
    view.detectChanges();
    expect(view.nativeElement.querySelectorAll('ui-toast [role=alert]')).toHaveLength(1);
    expect(view.nativeElement.textContent).toContain('Keine Verbindung zum Server möglich.');
    view.nativeElement.querySelector('button').click();
    view.detectChanges();
    expect(view.nativeElement.querySelector('[role=alert]')).toBeNull();
  });

  it('REQ-UI-02: ValidationProblemDetails transfers safe field errors and supports inline-only handling', () => {
    let failure: ApiError | undefined;
    api.post('listings', {}, { notifyOnError: false }).subscribe({ error: (error: ApiError) => failure = error });
    http.expectOne('/custom/listings').flush({ errors: { Price: ['SQL error: secret'] } },
      { status: 400, statusText: 'Bad Request' });
    expect(failure?.fieldErrors).toEqual({ Price: ['Bitte überprüfe dieses Feld.'] });
    expect(TestBed.inject(NotificationService).notices()).toEqual([]);
  });

  it('REQ-NF-01: keeps endpoint paths within the REST base', () => {
    expect(() => api.get('https://elsewhere.test/')).toThrow();
    expect(() => api.get('../outside')).toThrow();
    expect(() => api.get('%2e%2e/outside')).toThrow();
    expect(() => api.get('listings/%2foutside')).toThrow();

    api.post('listings/Fahrrad%20rot', 'text').subscribe();
    const request = http.expectOne('/custom/listings/Fahrrad%20rot');
    expect(request.request.headers.get('Content-Type')).toBe('application/json');
    expect(request.request.body).toBe('"text"');
    request.flush(null);
  });
});
