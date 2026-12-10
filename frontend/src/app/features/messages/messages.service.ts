import { computed, inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiClient } from '../../core/api';
import { AuthService } from '../auth/auth.service';
import { ConversationDetail, ConversationPage, Message } from './messages.models';

/** Seitengröße des Posteingangs (API erlaubt bis 100). */
export const INBOX_PAGE_SIZE = 20;

/** Nachrichten zwischen Käufer und Verkäufer (REQ-MSG-01, REQ-MSG-02). */
@Injectable({ providedIn: 'root' })
export class MessagesService {
  private readonly api = inject(ApiClient);
  private readonly auth = inject(AuthService);

  /**
   * Id des angemeldeten Benutzers aus dem Claim `sub` des Tokens. Nur für die Anzeige
   * (eigene Nachrichten, eigenes Inserat); Rechte prüft der Server.
   */
  readonly currentUserId = computed(() => subject(this.auth.token()));

  sendToListing(listingId: string, content: string): Observable<Message> {
    return this.api.post<Message>(`listings/${listingId}/messages`, { content }, { notifyOnError: false });
  }

  reply(conversationId: string, content: string): Observable<Message> {
    return this.api.post<Message>(`conversations/${conversationId}/messages`, { content }, { notifyOnError: false });
  }

  inbox(page: number): Observable<ConversationPage> {
    return this.api.get<ConversationPage>('conversations', { page, pageSize: INBOX_PAGE_SIZE }, { notifyOnError: false });
  }

  conversation(id: string): Observable<ConversationDetail> {
    return this.api.get<ConversationDetail>(`conversations/${id}`, undefined, { notifyOnError: false });
  }
}

function subject(token: string | null): string | null {
  const payload = token?.split('.')[1];
  if (!payload) return null;
  try {
    const json = atob(payload.replace(/-/g, '+').replace(/_/g, '/'));
    const sub: unknown = JSON.parse(json).sub;
    return typeof sub === 'string' && sub ? sub : null;
  } catch {
    return null;
  }
}
