import { InjectionToken, signal, Signal } from '@angular/core';

export const NAVIGATION_SIGNED_IN = new InjectionToken<Signal<boolean>>('NAVIGATION_SIGNED_IN', {
  providedIn: 'root',
  factory: () => signal(false).asReadonly(),
});

export const NAVIGATION_LOGOUT = new InjectionToken<() => void>('NAVIGATION_LOGOUT', {
  providedIn: 'root',
  factory: () => () => undefined,
});

/** Anzahl der Konversationen mit ungelesenen Nachrichten für das Badge (REQ-MSG-03). */
export const NAVIGATION_UNREAD_COUNT = new InjectionToken<Signal<number>>('NAVIGATION_UNREAD_COUNT', {
  providedIn: 'root',
  factory: () => signal(0).asReadonly(),
});
