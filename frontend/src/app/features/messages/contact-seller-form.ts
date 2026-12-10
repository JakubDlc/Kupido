import { Component, computed, inject, input, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { ApiError } from '../../core/api';
import { AuthService } from '../auth/auth.service';
import { MessageComposer } from './message-composer';
import { MessagesService } from './messages.service';

/** Kontaktformular auf der Inserat-Detailseite (REQ-MSG-01). */
@Component({
  selector: 'app-contact-seller-form',
  imports: [MessageComposer, RouterLink],
  template: `
    @if (!auth.signedIn()) {
      <section class="contact surface-panel" aria-labelledby="contact-heading">
        <h2 id="contact-heading">Verkäufer kontaktieren</h2>
        <p>
          <a routerLink="/login" [queryParams]="{ returnUrl: returnUrl() }">Melde dich an</a>,
          um dem Verkäufer zu schreiben.
        </p>
      </section>
    } @else if (!ownListing()) {
      <section class="contact surface-panel" aria-labelledby="contact-heading">
        <h2 id="contact-heading">Verkäufer kontaktieren</h2>
        <app-message-composer label="Deine Nachricht an den Verkäufer" submitLabel="Nachricht senden"
          [(text)]="text" [busy]="sending()" [error]="error()" (send)="send($event)" />
      </section>
    }
  `,
  styles: `
    :host:empty { display: none; }
    .contact { padding: 1.5rem; }
    h2 { font-size: 1.15rem; margin: 0 0 1rem; }
    p { margin: 0; }
  `,
})
export class ContactSellerForm {
  readonly listingId = input.required<string>();
  readonly sellerId = input.required<string>();

  protected readonly auth = inject(AuthService);
  private readonly messages = inject(MessagesService);
  private readonly router = inject(Router);

  protected readonly text = signal('');
  protected readonly sending = signal(false);
  protected readonly error = signal('');
  protected readonly ownListing = computed(() => this.messages.currentUserId() === this.sellerId());

  protected returnUrl(): string {
    return this.router.url;
  }

  protected send(content: string): void {
    this.sending.set(true);
    this.error.set('');
    this.messages.sendToListing(this.listingId(), content).subscribe({
      next: message => {
        this.sending.set(false);
        void this.router.navigate(['/messages', message.conversationId]);
      },
      error: (error: unknown) => {
        this.sending.set(false);
        this.error.set(sendErrorMessage(error));
      },
    });
  }
}

/** Verständliche Meldung für einen fehlgeschlagenen Sendeversuch (REQ-UI-02). */
export function sendErrorMessage(error: unknown): string {
  if (error instanceof ApiError) {
    if (error.status === 400) return 'Die Nachricht konnte nicht gesendet werden. Bitte überprüfe den Text.';
    if (error.status === 403) return 'Die Nachricht konnte nicht gesendet werden: Du bist an dieser Konversation nicht beteiligt.';
    if (error.status === 404) return 'Die Nachricht konnte nicht gesendet werden: Das Inserat oder die Konversation gibt es nicht mehr.';
    if (error.status === 0) return 'Die Nachricht konnte nicht gesendet werden: Keine Verbindung zum Server.';
  }
  return 'Die Nachricht konnte nicht gesendet werden. Bitte versuche es erneut.';
}
