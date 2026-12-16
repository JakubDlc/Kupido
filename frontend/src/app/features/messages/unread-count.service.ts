import { computed, effect, inject, Injectable, Injector, signal, untracked } from '@angular/core';
import { NavigationEnd, Router } from '@angular/router';
import { catchError, EMPTY, filter, Subject, switchMap } from 'rxjs';
import { ApiClient } from '../../core/api';
import { AuthService } from '../auth/auth.service';

interface UnreadCount {
  count: number;
}

/**
 * Anzahl der Konversationen mit ungelesenen Nachrichten für das Badge im Header (REQ-MSG-03).
 * Lädt erst nach `start()`; danach bei An-/Abmeldung, nach jedem Seitenwechsel und über `refresh()`.
 */
@Injectable({ providedIn: 'root' })
export class UnreadCountService {
  private readonly api = inject(ApiClient);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly injector = inject(Injector);

  private readonly state = signal(0);
  private readonly requests = new Subject<void>();
  private started = false;

  /** Anzahl für den angemeldeten Benutzer; für Gäste immer 0. */
  readonly count = computed(() => (this.auth.signedIn() ? this.state() : 0));

  constructor() {
    // switchMap: eine ältere Antwort überschreibt nie eine neuere.
    this.requests.pipe(
      switchMap(() => this.api.get<UnreadCount>('conversations/unread-count', undefined, { notifyOnError: false }).pipe(
        // Fehler still ignorieren: lieber ein veraltetes Badge als eine Meldung bei jedem Seitenwechsel.
        catchError(() => EMPTY),
      )),
    ).subscribe(result => this.state.set(result.count));
  }

  /** Startet das automatische Aktualisieren; mehrfacher Aufruf ist unschädlich. */
  start(): void {
    if (this.started) return;
    this.started = true;
    effect(() => {
      this.auth.token();
      untracked(() => this.refresh());
    }, { injector: this.injector });
    this.router.events.pipe(filter(event => event instanceof NavigationEnd)).subscribe(() => this.refresh());
  }

  /** Lädt die Anzahl neu, falls gestartet und angemeldet. Gäste lösen keine Anfrage aus. */
  refresh(): void {
    if (!this.started) return;
    if (!this.auth.signedIn()) {
      this.state.set(0);
      return;
    }
    this.requests.next();
  }
}
