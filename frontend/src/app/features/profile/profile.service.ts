import { inject, Injectable } from '@angular/core';
import { ApiClient } from '../../core/api';
import { UserProfile, Listing, PagedResult } from './profile.models';

@Injectable({ providedIn: 'root' })
export class ProfileService {
  private readonly api = inject(ApiClient);

  getProfile() { return this.api.get<UserProfile>('users/me'); }

  updateProfile(value: { name: string; location: string; phone: string }) {
    return this.api.put<UserProfile>('users/me', value);
  }

  getMyListings(page = 1, pageSize = 20) {
    return this.api.get<PagedResult<Listing>>('listings/mine', { page, pageSize });
  }
}
