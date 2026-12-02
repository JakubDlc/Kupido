import { isPlatformBrowser } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { computed, inject, Injectable, PLATFORM_ID, signal } from '@angular/core';
import { map, Observable, tap } from 'rxjs';
import { AuthCredentials, AuthResponse } from './auth.models';

const TOKEN_KEY = 'kupido.auth.token';
const API_BASE = '/api/auth';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly platformId = inject(PLATFORM_ID);
  private readonly tokenState = signal(this.readToken());

  readonly token = this.tokenState.asReadonly();
  readonly signedIn = computed(() => Boolean(this.tokenState()));

  register(credentials: AuthCredentials): Observable<void> {
    return this.http.post<void>(`${API_BASE}/register`, credentials);
  }

  login(credentials: AuthCredentials): Observable<void> {
    return this.http.post<AuthResponse>(`${API_BASE}/login`, credentials).pipe(
      tap(({ token }) => this.setToken(token)),
      map(() => undefined),
    );
  }

  logout(): void {
    if (isPlatformBrowser(this.platformId)) {
      localStorage.removeItem(TOKEN_KEY);
    }
    this.tokenState.set(null);
  }

  private setToken(token: string): void {
    if (isPlatformBrowser(this.platformId)) {
      localStorage.setItem(TOKEN_KEY, token);
    }
    this.tokenState.set(token);
  }

  private readToken(): string | null {
    return isPlatformBrowser(this.platformId) ? localStorage.getItem(TOKEN_KEY) : null;
  }
}

export const authTokenKey = TOKEN_KEY;
