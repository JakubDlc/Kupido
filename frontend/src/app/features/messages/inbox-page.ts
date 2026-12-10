import { DatePipe } from '@angular/common';
import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { UiAlert, UiBadge, UiButton, UiEmpty, UiSpinner } from '../../shared/ui';
import { ConversationSummary } from './messages.models';
import { MessagesService } from './messages.service';
import { participantName } from './participant';

/** Posteingang unter /messages (REQ-MSG-02). */
@Component({
  selector: 'app-inbox-page',
  imports: [DatePipe, RouterLink, UiAlert, UiBadge, UiButton, UiEmpty, UiSpinner],
  template: `
    <div class="secondary-page">
      <section class="surface-panel" aria-labelledby="inbox-heading">
        <h1 id="inbox-heading">Nachrichten</h1>

        @if (loading() && items().length === 0) {
          <ui-spinner label="Lade Nachrichten …" />
        } @else if (error() && items().length === 0) {
          <ui-alert kind="error">{{ error() }}</ui-alert>
        } @else if (items().length === 0) {
          <ui-empty title="Noch keine Nachrichten">
            <p>Schreibe einem Verkäufer über die Detailseite eines Inserats.</p>
            <a class="action action-primary" routerLink="/">Inserate entdecken</a>
          </ui-empty>
        } @else {
          <ul class="conversations">
            @for (conversation of items(); track conversation.id) {
              <li [class.unread]="conversation.hasUnread">
                <div class="head">
                  <a [routerLink]="['/messages', conversation.id]">{{ conversation.listingTitle }}</a>
                  @if (conversation.hasUnread) {
                    <ui-badge>Ungelesen</ui-badge>
                  }
                </div>
                <p class="person">{{ name(conversation) }}</p>
                <p class="preview">{{ conversation.lastMessagePreview }}</p>
                <time [attr.datetime]="conversation.lastMessageAt">
                  {{ conversation.lastMessageAt | date: 'dd.MM.yyyy, HH:mm' }}
                </time>
              </li>
            }
          </ul>
          @if (error()) {
            <ui-alert kind="error">{{ error() }}</ui-alert>
          }
          @if (hasMore()) {
            <button uiButton type="button" variant="outline" class="load-more" [busy]="loading()" (click)="loadMore()">
              Mehr laden
            </button>
          }
        }
      </section>
    </div>
  `,
  styles: `
    .conversations {
      display: grid;
      gap: var(--space-2, 0.5rem);
      list-style: none;
      margin: var(--space-4, 1.5rem) 0;
      padding: 0;
    }

    li {
      border: 1px solid var(--color-border);
      border-radius: var(--radius-md, 0.75rem);
      display: grid;
      gap: var(--space-1, 0.25rem);
      padding: var(--space-3, 1rem);
    }

    li.unread {
      background: var(--color-secondary);
      border-color: var(--color-primary);
      border-left-width: 4px;
    }

    li.unread a {
      font-weight: 700;
    }

    .head {
      align-items: center;
      display: flex;
      gap: var(--space-2, 0.5rem);
      justify-content: space-between;
    }

    .head a {
      font-weight: 600;
    }

    p {
      margin: 0;
    }

    .person,
    time {
      color: var(--color-muted);
      font-size: 0.875rem;
    }

    .preview {
      overflow: hidden;
      text-overflow: ellipsis;
      white-space: nowrap;
    }
  `,
})
export class InboxPage implements OnInit {
  private readonly messages = inject(MessagesService);

  protected readonly items = signal<ConversationSummary[]>([]);
  protected readonly loading = signal(true);
  protected readonly error = signal('');
  private readonly page = signal(0);
  private readonly totalCount = signal(0);
  protected readonly hasMore = computed(() => this.items().length < this.totalCount());

  ngOnInit(): void {
    this.load(1);
  }

  protected loadMore(): void {
    if (!this.loading()) this.load(this.page() + 1);
  }

  protected name(conversation: ConversationSummary): string {
    return participantName(conversation.otherParticipant);
  }

  private load(page: number): void {
    this.loading.set(true);
    this.error.set('');
    this.messages.inbox(page).subscribe({
      next: result => {
        this.items.update(items => [...items, ...result.items.filter(item => !items.some(known => known.id === item.id))]);
        this.page.set(result.page);
        this.totalCount.set(result.totalCount);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Deine Nachrichten konnten nicht geladen werden. Bitte versuche es erneut.');
        this.loading.set(false);
      },
    });
  }
}
