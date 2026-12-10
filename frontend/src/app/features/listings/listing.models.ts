export interface ListingDetail {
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
  sellerName: string;
  isSold: boolean;
}

/** Antwort von `POST /api/listings` (REQ-INS-01). */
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

/** Request-Body von `POST /api/listings`; Spiegelt `CreateListingRequest` der API. */
export interface CreateListing {
  title: string;
  description: string;
  price: number;
  category: string;
  location: string;
  condition: string;
  imageUrls: string[];
}
