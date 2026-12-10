import { DatePipe } from '@angular/common';
import { Component, effect, inject, input, signal, untracked } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Subscription } from 'rxjs';
import { ApiError } from '../../core/api';
import { UiAlert, UiSpinner } from '../../shared/ui';
import { sendErrorMessage } from './contact-seller-form';
import { MessageComposer } from './message-composer';
import { ConversationDetail, Message } from './messages.models';
import { MessagesService } from './messages.service';
import { participantName } from './participant';

/** Konversation unter /messages/:id mit Antwortfeld (REQ-MSG-01, REQ-MSG-02). */
@Component({
  selector: 'app-conversation-page',
  imports: [DatePipe, MessageComposer, RouterLink, UiAlert, UiSpinner],
  template: `
    <div class="secondary-page">
      <p><a routerLink="/messages">← Alle Nachrichten</a></p>

      @if (loading()) {
        <section class="surface-panel"><ui-spinner label="Lade Konversation …" /></section>
      } @else if (error()) {
        <section class="surface-panel">
          <h1>Konversation</h1>
          <ui-alert kind="error">{{ error() }}</ui-alert>
        </section>
      } @else if (conversation(); as current) {
        <section class="surface-panel conversation" aria-labelledby="conversation-heading">
          <header>
            <h1 id="conversation-heading">{{ current.listingTitle }}</h1>
            <p class="meta">
              Mit {{ otherName() }} ·
              <a [routerLink]="['/listings', current.listingId]">Zum Inserat</a>
            </p>
          </header>

          <ol class="messages" aria-label="Nachrichten">
            @for (message of current.messages; track message.id) {
              <li class="message" [class.own]="isOwn(message)">
                <p class="sender">{{ isOwn(message) ? 'Du' : otherName() }}</p>
                <p class="content">{{ message.content }}</p>
                <time [attr.datetime]="message.sentAt">{{ message.sentAt | date: 'dd.MM.yyyy, HH:mm' }}</time>
              </li>
            }
          </ol>

          <app-message-composer label="Antwort" submitLabel="Antworten"
            [(text)]="replyText" [busy]="sending()" [error]="sendError()" (send)="reply($event)" />
        </section>
      }
    </div>
  `,
  styles: `
    .conversation {
      display: grid;
      gap: var(--space-4, 1.5rem);
    }

    header h1 {
      margin: 0;
    }

    .meta {
      color: var(--color-muted);
      margin: var(--space-1, 0.25rem) 0 0;
    }

    .messages {
      display: grid;
      gap: var(--space-2, 0.5rem);
      list-style: none;
      margin: 0;
      padding: 0;
    }

    .message {
      background: var(--color-surface);
      border: 1px solid var(--color-border);
      border-radius: var(--radius-md, 0.75rem);
      justify-self: start;
      max-width: min(36rem, 85%);
      padding: var(--space-2, 0.5rem) var(--space-3, 1rem);
    }

    .message.own {
      background: var(--color-secondary);
      border-color: var(--color-primary);
      justify-self: end;
    }

    .message p {
      margin: 0;
    }

    .sender,
    time {
      color: var(--color-muted);
      font-size: 0.8125rem;
    }

    .sender {
      font-weight: 600;
    }

    .content {
      overflow-wrap: anywhere;
      white-space: pre-wrap;
    }
  `,
})
export class ConversationPage {
  /** Aus dem Routen-Parameter `:id` (withComponentInputBinding). */
  readonly id = input.required<string>();

  private readonly messages = inject(MessagesService);

  protected readonly conversation = signal<ConversationDetail | null>(null);
  protected readonly loading = signal(true);
  protected readonly error = signal('');
  protected readonly replyText = signal('');
  protected readonly sending = signal(false);
  protected readonly sendError = signal('');
  private request?: Subscription;

  constructor() {
    // Bei jedem Öffnen (auch Wechsel der :id) neu laden; das GET markiert als gelesen.
    effect(() => {
      const id = this.id();
      untracked(() => this.load(id));
    });
  }

  protected otherName(): string {
    const current = this.conversation();
    return current ? participantName(current.otherParticipant) : '';
  }

  protected isOwn(message: Message): boolean {
    return message.senderId === this.messages.currentUserId();
  }

  protected reply(content: string): void {
    const current = this.conversation();
    if (!current) return;
    this.sending.set(true);
    this.sendError.set('');
    this.messages.reply(current.id, content).subscribe({
      next: message => {
        this.conversation.update(value => value && { ...value, messages: [...value.messages, message] });
        this.replyText.set('');
        this.sending.set(false);
      },
      error: (error: unknown) => {
        this.sendError.set(sendErrorMessage(error));
        this.sending.set(false);
      },
    });
  }

  private load(id: string): void {
    this.request?.unsubscribe();
    this.loading.set(true);
    this.error.set('');
    this.conversation.set(null);
    this.replyText.set('');
    this.sendError.set('');
    this.request = this.messages.conversation(id).subscribe({
      next: conversation => {
        this.conversation.set(conversation);
        this.loading.set(false);
      },
      error: (error: unknown) => {
        this.error.set(loadErrorMessage(error));
        this.loading.set(false);
      },
    });
  }
}

function loadErrorMessage(error: unknown): string {
  if (error instanceof ApiError) {
    if (error.status === 403) return 'Du bist an dieser Konversation nicht beteiligt.';
    if (error.status === 404) return 'Diese Konversation gibt es nicht.';
  }
  return 'Die Konversation konnte nicht geladen werden. Bitte versuche es erneut.';
}
