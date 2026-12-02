import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { AuthService, authTokenKey } from './auth.service';

describe('AuthService', () => {
  let service: AuthService;
  let http: HttpTestingController;

  beforeEach(() => {
    vi.stubGlobal('localStorage', createStorage());
    TestBed.configureTestingModule({ imports: [HttpClientTestingModule] });
    service = TestBed.inject(AuthService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('REQ-AUTH-002: stores a token after a successful login', () => {
    service.login({ email: 'person@example.com', password: 'password' }).subscribe();
    const request = http.expectOne('/api/auth/login');
    expect(request.request.method).toBe('POST');
    request.flush({ token: 'jwt-token' });

    expect(service.signedIn()).toBe(true);
    expect(localStorage.getItem(authTokenKey)).toBe('jwt-token');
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
