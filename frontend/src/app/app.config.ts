import { ApplicationConfig, inject } from '@angular/core';
import { withInterceptors } from '@angular/common/http';
import { provideRouter, withComponentInputBinding, withInMemoryScrolling } from '@angular/router';
import { routes } from './app.routes';
import { provideKupidoApi } from './core/api';
import { NAVIGATION_LOGOUT, NAVIGATION_SIGNED_IN, NAVIGATION_UNREAD_COUNT } from './layout/header/navigation-state';
import { AuthService } from './features/auth/auth.service';
import { authInterceptor } from './features/auth/auth.interceptor';
import { UnreadCountService } from './features/messages/unread-count.service';

export const appConfig: ApplicationConfig = {
  providers: [
    provideKupidoApi(withInterceptors([authInterceptor])),
    { provide: NAVIGATION_SIGNED_IN, useFactory: () => inject(AuthService).signedIn },
    { provide: NAVIGATION_LOGOUT, useFactory: () => {
      const auth = inject(AuthService);
      return () => auth.logout();
    } },
    { provide: NAVIGATION_UNREAD_COUNT, useFactory: () => {
      const unread = inject(UnreadCountService);
      unread.start();
      return unread.count;
    } },
    provideRouter(
      routes,
      withComponentInputBinding(),
      withInMemoryScrolling({ scrollPositionRestoration: 'enabled' }),
    ),
  ],
};
