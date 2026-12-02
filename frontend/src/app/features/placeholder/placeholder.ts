import { Component, input } from '@angular/core';

@Component({
  template: `
    <section class="surface-panel">
      <h1>{{ heading() }}</h1>
      <p>Diese Seite ist im Aufbau.</p>
    </section>
  `,
})
export class Placeholder {
  readonly heading = input.required<string>();
}
