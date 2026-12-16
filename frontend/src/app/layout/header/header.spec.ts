import { signal } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { NAVIGATION_SIGNED_IN, NAVIGATION_UNREAD_COUNT } from './navigation-state';
import { Header } from './header';

describe('Header', () => {
  it('REQ-UI-01: updates guest navigation when Auth reports a signed-in user', async () => {
    const signedIn = signal(false);
    await TestBed.configureTestingModule({
      imports: [Header],
      providers: [provideRouter([]), { provide: NAVIGATION_SIGNED_IN, useValue: signedIn }],
    }).compileComponents();

    const fixture = TestBed.createComponent(Header);
    fixture.detectChanges();
    const header: HTMLElement = fixture.nativeElement;
    expect(header.querySelector('a[href="/login"]')).not.toBeNull();
    expect(header.querySelector('a[href="/register"]')).not.toBeNull();
    expect(header.querySelector('a[href="/profile"]')).toBeNull();

    signedIn.set(true);
    fixture.detectChanges();
    expect(header.querySelector('a[href="/login"]')).toBeNull();
    expect(header.querySelector('a[href="/register"]')).toBeNull();
    expect(header.querySelector('a[href="/profile"]')).not.toBeNull();
    expect(header.querySelector('a[href="/my-listings"]')).not.toBeNull();
  });

  describe('unread badge', () => {
    const signedIn = signal(true);
    const unread = signal(0);

    async function render(): Promise<ComponentFixture<Header>> {
      await TestBed.configureTestingModule({
        imports: [Header],
        providers: [
          provideRouter([]),
          { provide: NAVIGATION_SIGNED_IN, useValue: signedIn },
          { provide: NAVIGATION_UNREAD_COUNT, useValue: unread },
        ],
      }).compileComponents();
      const fixture = TestBed.createComponent(Header);
      fixture.detectChanges();
      return fixture;
    }

    const messagesLink = (header: HTMLElement) => header.querySelector<HTMLAnchorElement>('a[href="/messages"]')!;
    const badge = (header: HTMLElement) => messagesLink(header).querySelector('.nav-badge');

    beforeEach(() => {
      signedIn.set(true);
      unread.set(0);
    });

    it('REQ-MSG-03: shows the number of unread conversations next to "Nachrichten"', async () => {
      unread.set(3);
      const header = (await render()).nativeElement;

      expect(badge(header)?.textContent?.trim()).toBe('3');
      expect(badge(header)?.getAttribute('aria-hidden')).toBe('true');
      expect(messagesLink(header).textContent).toContain('(3 ungelesen)');
    });

    it('REQ-MSG-03: shows "9+" from 10 unread conversations', async () => {
      unread.set(12);
      const header = (await render()).nativeElement;

      expect(badge(header)?.textContent?.trim()).toBe('9+');
      expect(messagesLink(header).textContent).toContain('(12 ungelesen)');
    });

    it('REQ-MSG-03: shows no badge when nothing is unread', async () => {
      const header = (await render()).nativeElement;

      expect(badge(header)).toBeNull();
      expect(messagesLink(header).textContent?.trim()).toBe('Nachrichten');
    });

    it('REQ-MSG-03: hides the badge as soon as the count drops to 0', async () => {
      unread.set(1);
      const fixture = await render();
      expect(badge(fixture.nativeElement)).not.toBeNull();

      unread.set(0);
      fixture.detectChanges();

      expect(badge(fixture.nativeElement)).toBeNull();
    });

    it('REQ-MSG-03: shows no badge for guests', async () => {
      signedIn.set(false);
      unread.set(5);
      const header = (await render()).nativeElement;

      expect(badge(header)).toBeNull();
    });
  });
});
