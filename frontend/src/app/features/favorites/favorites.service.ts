import { computed, inject, Injectable, signal } from '@angular/core';
import { catchError, EMPTY, expand, map, Observable, reduce, tap, throwError } from 'rxjs';
import { ApiClient } from '../../core/api';
import { NotificationService } from '../../core/notifications';
import { AuthService } from '../auth/auth.service';
import { FavoritePage } from './favorites.models';

/** Höchste `pageSize`, die die Favoriten-API erlaubt. */
const ID_PAGE_SIZE = 100;
const LIST_PAGE_SIZE = 20;
const ADD_FAILED = 'Das Inserat konnte nicht gemerkt werden. Bitte versuche es erneut.';
const REMOVE_FAILED = 'Das Inserat konnte nicht aus der Merkliste entfernt werden. Bitte versuche es erneut.';

/** Merkliste des angemeldeten Benutzers (REQ-FAV-01). */
@Injectable({ providedIn: 'root' })
export class FavoritesService {
  private readonly api = inject(ApiClient);
  private readonly auth = inject(AuthService);
  private readonly notifications = inject(NotificationService);

  /** Token, für das `state` gilt; nach Logout oder Benutzerwechsel ist der Stand ungültig. */
  private readonly owner = signal<string | null>(null);
  private readonly state = signal<ReadonlySet<string>>(new Set());
  private loadingFor: string | null = null;

  private readonly current = computed(() => {
    const token = this.auth.token();
    return token !== null && this.owner() === token;
  });

  /** IDs der gemerkten Inserate; leer für Gäste. */
  readonly ids = computed<ReadonlySet<string>>(() => this.current() ? this.state() : new Set());
  /** `true`, sobald die IDs für den angemeldeten Benutzer geladen sind. */
  readonly loaded = computed(() => this.current());

  isFavorite(listingId: string): boolean {
    return this.ids().has(listingId);
  }

  /** Lädt die IDs aller Favoriten einmal pro Anmeldung. */
  ensureLoaded(): void {
    const token = this.auth.token();
    if (token === null || this.owner() === token || this.loadingFor === token) return;

    this.loadingFor = token;
    this.fetchPage(1, ID_PAGE_SIZE).pipe(
      expand(page => page.page * page.pageSize < page.totalCount && page.items.length > 0
        ? this.fetchPage(page.page + 1, ID_PAGE_SIZE)
        : EMPTY),
      reduce((ids, page) => {
        for (const item of page.items) ids.add(item.listingId);
        return ids;
      }, new Set<string>()),
    ).subscribe({
      next: ids => {
        if (this.auth.token() !== token) return;
        this.state.set(ids);
        this.owner.set(token);
      },
      error: () => this.notifications.show('Deine Merkliste konnte nicht geladen werden.'),
    }).add(() => {
      if (this.loadingFor === token) this.loadingFor = null;
    });
  }

  getPage(page: number, pageSize = LIST_PAGE_SIZE): Observable<FavoritePage> {
    return this.fetchPage(page, pageSize);
  }

  add(listingId: string): Observable<void> {
    return this.change(listingId, true);
  }

  remove(listingId: string): Observable<void> {
    return this.change(listingId, false);
  }

  /**
   * Optimistisch umschalten; bei Fehler alten Zustand wiederherstellen und Meldung zeigen.
   * Sind die IDs noch nicht geladen, gibt es keinen bekannten Zustand und nur die Anfrage wird gesendet.
   */
  private change(listingId: string, favorite: boolean): Observable<void> {
    const owner = this.current() ? this.owner() : null;
    if (owner !== null) this.setFavorite(listingId, favorite);

    const path = `favorites/${listingId}`;
    const request = favorite
      ? this.api.put<void>(path, null, { notifyOnError: false })
      : this.api.delete<void>(path, { notifyOnError: false });

    return request.pipe(
      map(() => undefined),
      catchError((error: unknown) => {
        if (owner !== null && this.owner() === owner) this.setFavorite(listingId, !favorite);
        this.notifications.show(favorite ? ADD_FAILED : REMOVE_FAILED);
        return throwError(() => error);
      }),
    );
  }

  private setFavorite(listingId: string, favorite: boolean): void {
    this.state.update(ids => {
      const next = new Set(ids);
      if (favorite) next.add(listingId); else next.delete(listingId);
      return next;
    });
  }

  private fetchPage(page: number, pageSize: number): Observable<FavoritePage> {
    return this.api.get<FavoritePage>('favorites', { page, pageSize }, { notifyOnError: false });
  }
}
