import { ApplicationConfig, inject } from '@angular/core';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { provideRouter, withComponentInputBinding, withInMemoryScrolling } from '@angular/router';
import { routes } from './app.routes';
import { NAVIGATION_LOGOUT, NAVIGATION_SIGNED_IN } from './layout/header/navigation-state';
import { AuthService } from './features/auth/auth.service';
import { authInterceptor } from './features/auth/auth.interceptor';

export const appConfig: ApplicationConfig = {
  providers: [
    provideHttpClient(withInterceptors([authInterceptor])),
    { provide: NAVIGATION_SIGNED_IN, useFactory: () => inject(AuthService).signedIn },
    { provide: NAVIGATION_LOGOUT, useFactory: () => {
      const auth = inject(AuthService);
      return () => auth.logout();
    } },
    provideRouter(
      routes,
      withComponentInputBinding(),
      withInMemoryScrolling({ scrollPositionRestoration: 'enabled' }),
    ),
  ],
};
