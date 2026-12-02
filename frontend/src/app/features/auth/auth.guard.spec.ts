import { TestBed } from '@angular/core/testing';
import { ActivatedRouteSnapshot, Router, RouterStateSnapshot } from '@angular/router';
import { authGuard } from './auth.guard';
import { AuthService, authTokenKey } from './auth.service';

describe('authGuard', () => {
  it('REQ-NF-002: redirects guests to login', () => {
    vi.stubGlobal('localStorage', createStorage());
    localStorage.removeItem(authTokenKey);
    const router = { createUrlTree: vi.fn((commands: unknown[]) => commands) } as unknown as Router;
    TestBed.configureTestingModule({ providers: [{ provide: Router, useValue: router }] });

    const result = TestBed.runInInjectionContext(() => authGuard(
      {} as ActivatedRouteSnapshot,
      { url: '/profile' } as RouterStateSnapshot,
    ));

    expect(router.createUrlTree).toHaveBeenCalledWith(['/login'], { queryParams: { returnUrl: '/profile' } });
    expect(result).toEqual(['/login']);
  });

  it('REQ-NF-002: allows a user with a token', () => {
    vi.stubGlobal('localStorage', createStorage());
    localStorage.setItem(authTokenKey, 'jwt-token');
    const router = { createUrlTree: vi.fn() } as unknown as Router;
    TestBed.configureTestingModule({ providers: [{ provide: Router, useValue: router }] });

    const result = TestBed.runInInjectionContext(() => authGuard(
      {} as ActivatedRouteSnapshot,
      { url: '/profile' } as RouterStateSnapshot,
    ));

    expect(result).toBe(true);
    expect(router.createUrlTree).not.toHaveBeenCalled();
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
