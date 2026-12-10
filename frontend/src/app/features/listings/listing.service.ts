import { inject, Injectable } from '@angular/core';
import { ApiClient } from '../../core/api';
import { CreateListing, Listing, ListingDetail } from './listing.models';

@Injectable({ providedIn: 'root' })
export class ListingService {
  private readonly api = inject(ApiClient);

  /** Öffentlicher Detailabruf (REQ-INS-04); Fehler zeigt die Seite selbst an. */
  getById(id: string) {
    return this.api.get<ListingDetail>(`listings/${id}`, undefined, { notifyOnError: false });
  }

  /** Legt ein Inserat für den angemeldeten Benutzer an (REQ-INS-01); Fehler zeigt das Formular an. */
  create(listing: CreateListing) {
    return this.api.post<Listing>('listings', listing, { notifyOnError: false });
  }
}
