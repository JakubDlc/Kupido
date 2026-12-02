import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { NAVIGATION_SIGNED_IN } from './navigation-state';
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
});
