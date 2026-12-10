import { DOCUMENT } from '@angular/common';
import { TestBed } from '@angular/core/testing';
import { ThemeService } from './theme.service';

describe('ThemeService (REQ-UI-01)', () => {
  const key = 'kupido-theme';
  let values: Map<string, string>;
  let root: HTMLElement;

  beforeEach(() => {
    values = new Map();
    root = document.createElement('html');
    TestBed.configureTestingModule({
      providers: [{ provide: DOCUMENT, useValue: {
        documentElement: root,
        defaultView: { localStorage: {
          getItem: (name: string) => values.get(name) ?? null,
          setItem: (name: string, value: string) => values.set(name, value),
        } },
      } }],
    });
  });

  it('defaults to system and persists explicit choices', () => {
    const theme = TestBed.inject(ThemeService);
    expect(theme.preference()).toBe('system');
    theme.set('dark');
    expect(root.dataset['theme']).toBe('dark');
    expect(values.get(key)).toBe('dark');
    theme.set('light');
    expect(root.dataset['theme']).toBe('light');
    theme.set('system');
    expect(root.hasAttribute('data-theme')).toBe(false);
    expect(values.get(key)).toBe('system');
  });

  it('restores a saved preference', () => {
    values.set(key, 'dark');
    const theme = TestBed.inject(ThemeService);
    expect(theme.preference()).toBe('dark');
    expect(root.dataset['theme']).toBe('dark');
  });
});
