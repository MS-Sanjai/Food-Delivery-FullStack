import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable, map, catchError, of, BehaviorSubject } from 'rxjs';
export interface MenuItem {
  restaurantId: number;
  menuItemId: number;
  itemCode: string;
  itemName: string;
  itemNameArabic: string;
  description: string;
  itemType: string;
  image: string;
  priceLarge: number;
  priceSmall: number;
  status: string;
  quantity: number;
  menuCategory: string;
  subCategory: string;
  defaultKitchenNotes: string[];
}

export interface Restaurant {
  restaurantId: number;
  code: string;
  restaurantName: string;
  location: string;
  street: string;
  emirates: string;
  country: string;
  itemType: string;
  specialOffer?: string;
  restaurantImageUrl: string;
  coverImageUrl?: string;
  menuItems: MenuItem[];
}
@Injectable({
  providedIn: 'root',
})
export class RestaurantService {
  private url = 'http://localhost:5164/api/';

  private searchSource = new BehaviorSubject<string>('');
  currentSearchTerm = this.searchSource.asObservable();
private isSearchActive = new BehaviorSubject<boolean>(false);
searchActive$ = this.isSearchActive.asObservable();
  constructor(private http: HttpClient) {}
changeSearchTerm(term: string) {
  this.searchSource.next(term);
}
 setSearchActive(state: boolean) {
  this.isSearchActive.next(state);
}
  getRestaurantMainImage(restaurant: Restaurant): string {
    return (
      restaurant.restaurantImageUrl ||
      restaurant.coverImageUrl ||
      'assets/images/1.png'
    );
  }

  getRestaurantMenu(restaurantId: number) {
    return this.http.get(`${this.url}Restaurant/menuItems/${restaurantId}`);
  }
  getRestaurant(): Observable<Restaurant[]> {
    return this.http.get<Restaurant[]>(`${this.url}Restaurant/restaurant`);
  }
  getRestaurantById(id: number) {
    return this.http.get<Restaurant>(
      `${this.url}Restaurant/restaurantById/${id}`,
    );
  }

  getRestaurantsByCategory(categoryName: string): Observable<Restaurant[]> {
    return this.http.get<Restaurant[]>(
      `${this.url}Restaurant/RestaurantByCategory/${categoryName}`,
    );
  }
}
