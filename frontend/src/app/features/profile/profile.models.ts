export interface UserProfile {
  id: string;
  email: string;
  name: string;
  location: string | null;
  phone: string | null;
}

export interface Listing {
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

export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
}
