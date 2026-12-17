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
  /** Anzahl der Benutzer, die das Inserat gemerkt haben (REQ-FAV-02). */
  favoriteCount: number;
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

/** Request-Body von `PUT /api/listings/{id}` (REQ-INS-02); gleiche Felder wie beim Anlegen. */
export type UpdateListing = CreateListing;
