import { inject, Injectable } from '@angular/core';
import { ApiClient } from '../../core/api';
import { CreateListing, Listing, ListingDetail, UpdateListing } from './listing.models';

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

  /** Ersetzt ein eigenes Inserat (REQ-INS-02); Fehler zeigt die Bearbeiten-Seite an. */
  update(id: string, listing: UpdateListing) {
    return this.api.put<Listing>(`listings/${id}`, listing, { notifyOnError: false });
  }

  /** Lädt ein Bild zu einem bestehenden Inserat hoch (REQ-INS-05); Fehler zeigt das Formular an. */
  uploadImage(listingId: string, file: File) {
    const formData = new FormData();
    formData.append('file', file);
    return this.api.post<Listing>(`listings/${listingId}/images`, formData, { notifyOnError: false });
  }
}
