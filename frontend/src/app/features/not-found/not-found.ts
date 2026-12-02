import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  imports: [RouterLink],
  template: `
    <section class="surface-panel">
      <h1>Seite nicht gefunden</h1>
      <p>Die angeforderte Seite ist unter dieser Adresse nicht verfügbar.</p>
      <a class="action action-primary" routerLink="/">Zur Startseite</a>
    </section>
  `,
})
export class NotFound {}
