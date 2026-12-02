import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  imports: [RouterLink],
  template: `
    <section class="hero">
      <div class="hero-content">
        <h1>Gebrauchtes kaufen und verkaufen.</h1>
        <p>Der Kleinanzeigen-Marktplatz für Dinge, die du weitergeben möchtest.</p>
        <a class="action action-primary" routerLink="/listings/create">Inserat erstellen</a>
      </div>
    </section>
    <section class="overview" aria-labelledby="listing-heading">
      <h2 id="listing-heading">Aktuelle Inserate</h2>
      <p>Die Inseratübersicht ist im Aufbau.</p>
    </section>
  `,
  styles: `
    .hero {
      background: var(--color-secondary);
      border: 1px solid var(--color-border);
      border-radius: var(--radius-lg);
      display: grid;
      min-height: clamp(18rem, 34vw, 26rem);
      padding: clamp(1.25rem, 6vw, 5rem);
    }

    .hero-content {
      align-self: center;
      max-width: 43rem;
    }

    h1 {
      font-size: clamp(2.15rem, 5.2vw, 4.25rem);
      letter-spacing: -0.055em;
      line-height: 1.02;
      margin: 0;
      text-wrap: balance;
    }

    .hero p {
      max-width: 37ch;
      margin-block: var(--space-4) var(--space-5);
    }

    .overview {
      padding-block: var(--space-6);
    }

    h2 {
      margin: 0 0 var(--space-2);
    }

    .overview p {
      color: var(--color-muted);
      margin: 0;
    }
  `,
})
export class Home {}
