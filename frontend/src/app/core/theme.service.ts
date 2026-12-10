import { DOCUMENT } from '@angular/common';
import { Injectable, inject, signal } from '@angular/core';

export type ThemePreference = 'system' | 'light' | 'dark';

@Injectable({ providedIn: 'root' })
export class ThemeService {
  private readonly document = inject(DOCUMENT);
  private readonly storageKey = 'kupido-theme';
  private readonly selected = signal<ThemePreference>(this.restore());
  readonly preference = this.selected.asReadonly();

  constructor() {
    this.apply(this.selected());
  }

  set(value: ThemePreference): void {
    this.selected.set(value);
    this.apply(value);
    try { this.document.defaultView?.localStorage.setItem(this.storageKey, value); } catch { /* Storage unavailable */ }
  }

  private restore(): ThemePreference {
    try {
      const value = this.document.defaultView?.localStorage.getItem(this.storageKey);
      if (value === 'light' || value === 'dark') return value;
    } catch { /* Storage unavailable */ }
    return 'system';
  }

  private apply(value: ThemePreference): void {
    if (value === 'system') this.document.documentElement.removeAttribute('data-theme');
    else this.document.documentElement.setAttribute('data-theme', value);
  }
}
