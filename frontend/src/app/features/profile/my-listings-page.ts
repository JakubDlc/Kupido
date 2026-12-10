import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, inject, OnInit } from '@angular/core';
import { RouterLink } from '@angular/router';
import { UiAlert, UiImage, UiPrice, UiSpinner } from '../../shared/ui';
import { ProfileService } from './profile.service';
import { Listing } from './profile.models';

@Component({
  selector: 'app-my-listings-page',
  standalone: true,
  imports: [CommonModule, RouterLink, UiAlert, UiImage, UiPrice, UiSpinner],
  templateUrl: './my-listings-page.html',
  styleUrl: './my-listings-page.css',
})
export class MyListingsPage implements OnInit {
  private readonly service = inject(ProfileService);
  private readonly changeDetector = inject(ChangeDetectorRef);
  protected listings: Listing[] = [];
  protected loading = true;
  protected error = '';

  ngOnInit(): void {
    this.service.getMyListings().subscribe({
      next: page => { this.listings = page.items; this.loading = false; this.changeDetector.detectChanges(); },
      error: () => { this.error = 'Deine Inserate konnten nicht geladen werden.'; this.loading = false; this.changeDetector.detectChanges(); },
    });
  }

  protected get activeCount(): number { return this.listings.filter(listing => !listing.isSold).length; }

  protected status(listing: Listing): string { return listing.isSold ? 'Verkauft' : 'Aktiv'; }
}
