import { isPlatformBrowser } from '@angular/common';
import { ApiClient } from '../../core/api';
import { computed, inject, Injectable, PLATFORM_ID, signal } from '@angular/core';
import { map, Observable, tap } from 'rxjs';
import { AuthCredentials, AuthResponse } from './auth.models';

const TOKEN_KEY = 'kupido.auth.token';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly api = inject(ApiClient);
  private readonly platformId = inject(PLATFORM_ID);
  private readonly tokenState = signal(this.readToken());

  readonly token = this.tokenState.asReadonly();
  readonly signedIn = computed(() => Boolean(this.tokenState()));

  register(credentials: AuthCredentials): Observable<void> {
    return this.api.post<void>('auth/register', credentials, { notifyOnError: false });
  }

  login(credentials: AuthCredentials): Observable<void> {
    return this.api.post<AuthResponse>('auth/login', credentials, { notifyOnError: false }).pipe(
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
