import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-footer',
  imports: [RouterLink],
  template: `
    <footer>
      <div class="page-container footer-content">
        <a routerLink="/">Kupido</a>
        <a href="/demo-image-credits.html">Demo-Fotos und Lizenzen</a>
        <span>Ein Schulprojekt der 4AHINF</span>
      </div>
    </footer>
  `,
  styles: `
    footer {
      background: var(--color-surface);
      border-top: 1px solid var(--color-border);
      color: var(--color-muted);
      font-size: var(--font-sm);
    }

    .footer-content {
      align-items: baseline;
      display: flex;
      flex-wrap: wrap;
      gap: var(--space-2) var(--space-4);
      justify-content: space-between;
      padding-block: var(--space-5);
    }

    a {
      color: var(--color-text);
      font-weight: var(--weight-bold);
    }
  `,
})
export class Footer {}
