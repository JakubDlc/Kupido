import { inject, Injectable } from '@angular/core';
import { ApiClient } from '../../core/api';
import { ListingDetail } from './listing.models';

@Injectable({ providedIn: 'root' })
export class ListingService {
  private readonly api = inject(ApiClient);

  /** Öffentlicher Detailabruf (REQ-INS-04); Fehler zeigt die Seite selbst an. */
  getById(id: string) {
    return this.api.get<ListingDetail>(`listings/${id}`, undefined, { notifyOnError: false });
  }
}
