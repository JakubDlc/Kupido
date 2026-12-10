import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { ApiError, provideKupidoApi } from '../../core/api';
import { NotificationService } from '../../core/notifications';
import { AuthService, authTokenKey } from './auth.service';

describe('AuthService', () => {
  let service: AuthService;
  let http: HttpTestingController;

  beforeEach(() => {
    vi.stubGlobal('localStorage', createStorage());
    TestBed.configureTestingModule({ providers: [provideKupidoApi(), provideHttpClientTesting()] });
    service = TestBed.inject(AuthService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    http.verify();
    vi.unstubAllGlobals();
  });

  it('REQ-AUTH-002: stores a token after a successful login', () => {
    service.login({ email: 'person@example.com', password: 'password' }).subscribe();
    const request = http.expectOne('/api/auth/login');
    expect(request.request.method).toBe('POST');
    request.flush({ token: 'jwt-token' });

    expect(service.signedIn()).toBe(true);
    expect(localStorage.getItem(authTokenKey)).toBe('jwt-token');
  });

  it('REQ-UI-02: normalizes login 401 for inline handling without a toast', () => {
    let failure: unknown;
    service.login({ email: 'person@example.com', password: 'password' }).subscribe({
      error: error => failure = error,
    });
    http.expectOne('/api/auth/login').flush({ detail: 'internal detail' },
      { status: 401, statusText: 'Unauthorized' });
    expect(failure).toBeInstanceOf(ApiError);
    expect(failure).toMatchObject({ status: 401 });
    expect(TestBed.inject(NotificationService).notices()).toEqual([]);
    expect(service.signedIn()).toBe(false);
  });

  it('REQ-AUTH-002: logout removes the token and signed-in state', () => {
    service.login({ email: 'person@example.com', password: 'password' }).subscribe();
    http.expectOne('/api/auth/login').flush({ token: 'jwt-token' });
    expect(service.signedIn()).toBe(true);

    service.logout();

    expect(service.signedIn()).toBe(false);
    expect(localStorage.getItem(authTokenKey)).toBeNull();
  });
});

function createStorage(): Storage {
  const values = new Map<string, string>();
  return {
    getItem: key => values.get(key) ?? null,
    setItem: (key, value) => values.set(key, value),
    removeItem: key => values.delete(key),
    clear: () => values.clear(),
    key: index => [...values.keys()][index] ?? null,
    get length() { return values.size; },
  };
}
