/** Eintrag der Merkliste, wie ihn `GET /api/favorites` liefert (REQ-FAV-01). */
export interface FavoriteItem {
  listingId: string;
  title: string;
  price: number;
  thumbnailUrl: string | null;
  favoritedAt: string;
}

export interface FavoritePage {
  items: FavoriteItem[];
  page: number;
  pageSize: number;
  totalCount: number;
}
