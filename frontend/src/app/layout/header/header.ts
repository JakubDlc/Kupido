import { Component, ElementRef, inject, signal, viewChild } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { ThemePreference, ThemeService } from '../../core/theme.service';
import { NAVIGATION_LOGOUT, NAVIGATION_SIGNED_IN } from './navigation-state';

@Component({
  selector: 'app-header',
  imports: [RouterLink, RouterLinkActive],
  templateUrl: './header.html',
  styleUrl: './header.css',
})
export class Header {
  protected readonly theme = inject(ThemeService);
  protected changeTheme(event: Event): void {
    this.theme.set((event.target as HTMLSelectElement).value as ThemePreference);
  }
  protected readonly signedIn = inject(NAVIGATION_SIGNED_IN);
  private readonly logoutAction = inject(NAVIGATION_LOGOUT);
  protected readonly menuOpen = signal(false);
  private readonly menuToggle = viewChild.required<ElementRef<HTMLButtonElement>>('menuToggle');

  protected closeMenu(restoreFocus: boolean): void {
    if (!this.menuOpen()) {
      return;
    }
    this.menuOpen.set(false);
    if (restoreFocus && this.menuToggle().nativeElement.offsetWidth > 0) {
      this.menuToggle().nativeElement.focus();
    }
  }

  protected logout(): void {
    this.logoutAction();
    this.closeMenu(false);
  }
}
