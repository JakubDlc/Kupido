import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, inject, OnInit } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ProfileService } from './profile.service';
import { Listing } from './profile.models';

@Component({
  selector: 'app-my-listings-page',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './my-listings-page.html',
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

  protected status(listing: Listing): string { return listing.isSold ? 'Verkauft' : 'Aktiv'; }
}
