import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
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
  protected listings: Listing[] = [];
  protected loading = true;
  protected error = '';

  ngOnInit(): void {
    this.service.getMyListings().subscribe({
      next: page => { this.listings = page.items; this.loading = false; },
      error: () => { this.error = 'Deine Inserate konnten nicht geladen werden.'; this.loading = false; },
    });
  }

  protected status(listing: Listing): string { return listing.isSold ? 'Verkauft' : 'Aktiv'; }
}
