import { Component, inject, Injectable, signal } from '@angular/core';
import { UiToast } from '../shared/ui';

type NoticeKind = 'error' | 'success' | 'info';

interface Notice {
  readonly id: number;
  readonly message: string;
  readonly kind: NoticeKind;
}

@Injectable({ providedIn: 'root' })
export class NotificationService {
  private readonly active = signal<readonly Notice[]>([]);
  private nextId = 0;
  readonly notices = this.active.asReadonly();

  show(message: string, kind: NoticeKind = 'error') {
    this.active.update((notices) => notices.some((notice) => notice.message === message && notice.kind === kind)
      ? notices
      : [...notices, { id: ++this.nextId, message, kind }]);
  }

  dismiss(id: number) {
    this.active.update((notices) => notices.filter((notice) => notice.id !== id));
  }
}

@Component({
  selector: 'app-notification-outlet',
  imports: [UiToast],
  template: `
    @for (notice of notifications.notices(); track notice.id) {
      <ui-toast [message]="notice.message" [kind]="notice.kind"
        (dismiss)="notifications.dismiss(notice.id)" />
    }
  `,
  styles: `
    :host { display: grid; gap: var(--space-2); }
  `,
})
export class NotificationOutlet {
  protected readonly notifications = inject(NotificationService);
}
