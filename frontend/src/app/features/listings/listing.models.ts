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
