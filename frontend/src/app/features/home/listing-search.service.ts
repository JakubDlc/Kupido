import { inject, Injectable } from '@angular/core';
import { ApiClient } from '../../core/api';

export interface ListingSearchItem {
  id: string;
  title: string;
  description: string;
  price: number;
  category: string;
  location: string;
  condition: string;
  imageUrls: string[];
  createdAt: string;
  sellerId: string;
  isSold: boolean;
}

export interface ListingSearchResponse {
  items: ListingSearchItem[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}

export interface ListingSearchParams {
  q?: string;
  category?: string;
  location?: string;
  condition?: string;
  minPrice?: number;
  maxPrice?: number;
  sort: 'newest' | 'price_asc' | 'price_desc';
  page: number;
  pageSize: number;
}

@Injectable({ providedIn: 'root' })
export class ListingSearchService {
  private readonly api = inject(ApiClient);

  search(params: ListingSearchParams) {
    const query: Record<string, string | number> = {
      sort: params.sort,
      page: params.page,
      pageSize: params.pageSize,
    };
    if (params.q?.trim()) query['q'] = params.q.trim();
    if (params.category?.trim()) query['category'] = params.category.trim();
    if (params.location?.trim()) query['location'] = params.location.trim();
    if (params.condition?.trim()) query['condition'] = params.condition.trim();
    if (params.minPrice !== undefined && params.minPrice !== null) query['minPrice'] = params.minPrice;
    if (params.maxPrice !== undefined && params.maxPrice !== null) query['maxPrice'] = params.maxPrice;
    return this.api.get<ListingSearchResponse>('listings', query);
  }
}
