export interface Category {
  categoryId: number;
  restaurantId: number;
  categoryName: string;
  imageUrl: string | null;
  imageFileName: string | null;
  imageContentType: string | null;
}