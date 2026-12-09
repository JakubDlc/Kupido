import {
  HttpClient,
  HttpContext,
  HttpContextToken,
  HttpErrorResponse,
  HttpFeature,
  HttpFeatureKind,
  HttpInterceptorFn,
  provideHttpClient,
  withInterceptors,
} from '@angular/common/http';
import { inject, Injectable, InjectionToken } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { NotificationService } from './notifications';

function endpointPath(path: string): string {
  const segments = path.split('/').map(decodeURIComponent);
  for (const decoded of segments) {
    if (!decoded || decoded === '.' || decoded === '..' || /[/\\:#?%\u0000-\u001f\u007f]/.test(decoded)) {
      throw new Error('ApiClient expects a path relative to the API base.');
    }
  }
  return segments.map(encodeURIComponent).join('/');
}

export const API_BASE_URL = new InjectionToken<string>('API base URL', {
  providedIn: 'root',
  factory: () => '/api',
});

export function apiBasePath(): string {
  const base = inject(API_BASE_URL).replace(/\/+$/, '');
  if (!base.startsWith('/')) {
    throw new Error('API_BASE_URL must be an origin-relative API path.');
  }
  return '/' + endpointPath(base.slice(1));
}

type Parameter = string | number | boolean;
type Query = Record<string, Parameter | readonly Parameter[]>;

interface ApiOptions {
  query?: Query;
  notifyOnError?: boolean;
  context?: HttpContext;
}

type MutationBody = object | string | number | boolean | null;

const handleResponseError = new HttpContextToken(() => ({ active: false, notify: false }));

const messages: Readonly<Record<number, string>> = {
  0: 'Keine Verbindung zum Server möglich.',
  400: 'Bitte überprüfe deine Eingaben.',
  401: 'Du musst angemeldet sein, um diese Aktion auszuführen.',
  403: 'Du hast keine Berechtigung für diese Aktion.',
  404: 'Der angeforderte Inhalt wurde nicht gefunden.',
  409: 'Die Aktion konnte aufgrund eines Konflikts nicht ausgeführt werden.',
  422: 'Bitte überprüfe deine Eingaben.',
  429: 'Zu viele Anfragen. Bitte versuche es in Kürze erneut.',
};

export class ApiError extends Error {
  constructor(
    readonly status: number,
    readonly fieldErrors: Readonly<Record<string, readonly string[]>>,
  ) {
    super(messages[status] ?? 'Ein unerwarteter Fehler ist aufgetreten. Bitte versuche es später erneut.');
  }
}

function toApiError(response: HttpErrorResponse): ApiError {
  const fields: Record<string, string[]> = Object.create(null);
  const errors: unknown = response.error?.errors;
  if ((response.status === 400 || response.status === 422) && errors &&
      typeof errors === 'object' && !Array.isArray(errors)) {
    for (const [field, values] of Object.entries(errors)) {
      if (/^[\w.\[\]-]{1,120}$/.test(field) && Array.isArray(values) && values.length) {
        fields[field] = ['Bitte überprüfe dieses Feld.'];
      }
    }
  }
  return new ApiError(response.status, fields);
}

const apiErrorInterceptor: HttpInterceptorFn = (request, next) => {
  const policy = request.context.get(handleResponseError);
  if (!policy.active) return next(request);

  const notifications = inject(NotificationService);
  return next(request).pipe(catchError((failure: unknown) => {
    if (!(failure instanceof HttpErrorResponse)) return throwError(() => failure);

    const error = toApiError(failure);
    if (policy.notify) notifications.show(error.message);
    return throwError(() => error);
  }));
};

export function provideKupidoApi(...features: HttpFeature<HttpFeatureKind>[]) {
  // Downstream interceptors receive the original HTTP response before it is normalized.
  return provideHttpClient(withInterceptors([apiErrorInterceptor]), ...features);
}

@Injectable({ providedIn: 'root' })
export class ApiClient {
  private readonly base = apiBasePath();
  private readonly http = inject(HttpClient);

  get<T>(path: string, query?: Query, options?: ApiOptions) {
    return this.request<T>('GET', path, undefined, { ...options, query: query ?? options?.query });
  }

  post<T>(path: string, body: MutationBody, options?: ApiOptions) {
    return this.request<T>('POST', path, body, options);
  }

  put<T>(path: string, body: MutationBody, options?: ApiOptions) {
    return this.request<T>('PUT', path, body, options);
  }

  patch<T>(path: string, body: MutationBody, options?: ApiOptions) {
    return this.request<T>('PATCH', path, body, options);
  }

  delete<T = void>(path: string, options?: ApiOptions) {
    return this.request<T>('DELETE', path, undefined, options);
  }

  private request<T>(method: string, path: string, body: MutationBody | undefined, options?: ApiOptions) {
    const endpoint = endpointPath(path.replace(/^\//, ''));
    const context = new HttpContext();
    const callerContext = options?.context;
    if (callerContext) {
      for (const token of callerContext.keys()) {
        context.set(token, callerContext.get(token));
      }
    }
    context.set(handleResponseError, { active: true, notify: options?.notifyOnError !== false });

    const json = body !== undefined && !(body instanceof FormData);
    return this.http.request<T>(method, `${this.base}/${endpoint}`, {
      body: json && (typeof body !== 'object' || body === null) ? JSON.stringify(body) : body,
      headers: json ? { 'Content-Type': 'application/json' } : undefined,
      context,
      params: options?.query,
    });
  }
}
