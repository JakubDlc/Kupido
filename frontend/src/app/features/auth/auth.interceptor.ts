import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { apiBasePath } from '../../core/api';
import { AuthService } from './auth.service';

export const authInterceptor: HttpInterceptorFn = (request, next) => {
  const base = apiBasePath();
  const url = request.url.split('?')[0];
  const isPublicAuth = url === `${base}/auth/login` || url === `${base}/auth/register`;
  if (!url.startsWith(`${base}/`) || isPublicAuth) {
    return next(request);
  }

  const token = inject(AuthService).token();
  return token
    ? next(request.clone({ setHeaders: { Authorization: `Bearer ${token}` } }))
    : next(request);
};
