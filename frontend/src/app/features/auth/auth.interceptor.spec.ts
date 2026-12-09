import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { authInterceptor } from './auth.interceptor';
import { AuthService, authTokenKey } from './auth.service';

describe('authInterceptor', () => {
  let http: HttpTestingController;
  let client: HttpClient;

  beforeEach(() => {
    vi.stubGlobal('localStorage', createStorage());
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([authInterceptor])),
        provideHttpClientTesting(),
      ],
    });
    client = TestBed.inject(HttpClient);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    http.verify();
    vi.unstubAllGlobals();
  });

  it('REQ-NF-002: attaches the bearer token to protected API requests', () => {
    localStorage.setItem(authTokenKey, 'jwt-token');
    TestBed.inject(AuthService);
    client.get('/api/listings').subscribe();

    const request = http.expectOne('/api/listings');
    expect(request.request.headers.get('Authorization')).toBe('Bearer jwt-token');
    request.flush({});
  });

  it('REQ-NF-01: attaches the token to auth/me but not to a non-API URL', () => {
    localStorage.setItem(authTokenKey, 'jwt-token');
    client.get('/api/auth/me').subscribe();
    const profile = http.expectOne('/api/auth/me');
    expect(profile.request.headers.get('Authorization')).toBe('Bearer jwt-token');
    profile.flush({});

    client.get('https://elsewhere.test/api/auth/me').subscribe();
    const external = http.expectOne('https://elsewhere.test/api/auth/me');
    expect(external.request.headers.has('Authorization')).toBe(false);
    external.flush({});
  });

  it('REQ-NF-002: does not attach a token to auth requests', () => {
    localStorage.setItem(authTokenKey, 'jwt-token');
    TestBed.inject(AuthService);
    client.post('/api/auth/login', {}).subscribe();

    const request = http.expectOne('/api/auth/login');
    expect(request.request.headers.has('Authorization')).toBe(false);
    request.flush({});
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
