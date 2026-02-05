import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable } from 'rxjs';

export interface CartItem {
  id: number;
  name: string;
  price: number;
  quantity: number;
  size: string;
  kitchenNotes: string;
}
export interface Address {
  addressId?: number;
  flatNo: string;
  street: string;
  area: string;
  emiratesId: number;
  countryId: number;
}
@Injectable({
  providedIn: 'root'
})
export class CartService {
  private baseUrl = 'http://localhost:5164/api/Customer';
  private cartItems: CartItem[] = [];
  private cartSubject = new BehaviorSubject<CartItem[]>([]);
  private currentRestaurantId: number = 0;

  cart$ = this.cartSubject.asObservable();

  constructor(private http: HttpClient) {

    const savedCart = localStorage.getItem('app_cart');
    if (savedCart) {
      this.cartItems = JSON.parse(savedCart);
      this.cartSubject.next([...this.cartItems]);
    }
  }

  setRestaurantId(id: number) {
    this.currentRestaurantId = id;
    localStorage.setItem('active_res_id', id.toString());
  }

  getRestaurantId(): number {
    if (this.currentRestaurantId === 0) {
      this.currentRestaurantId = Number(localStorage.getItem('active_res_id')) || 0;
    }
    return this.currentRestaurantId;
  }

  addToCart(item: any, selectedSize: string, selectedPrice: number, notes: string = '') {
    // Check for existing item with SAME id, SAME size, and SAME notes
    const existingItem = this.cartItems.find(i =>
      i.id === item.menuItemId &&
      i.size === selectedSize &&
      i.kitchenNotes === notes
    );

    if (existingItem) {
      existingItem.quantity += 1;
    } else {
      this.cartItems.push({
        id: item.menuItemId,
        name: item.itemName,
        price: selectedPrice,
        quantity: 1,
        size: selectedSize,
        kitchenNotes: notes
      });
    }
    this.updateCart();
  }

  updateQuantity(id: number, size: string, notes: string, change: number) {
    const item = this.cartItems.find(i =>
      i.id === id &&
      i.size === size &&
      i.kitchenNotes === notes
    );

    if (item) {
      item.quantity += change;
      if (item.quantity <= 0) {
        this.cartItems = this.cartItems.filter(i =>
          !(i.id === id && i.size === size && i.kitchenNotes === notes)
        );
      }
      this.updateCart();
    }
  }

  getSubTotal() {
    return this.cartItems.reduce((acc, item) => acc + (item.price * item.quantity), 0);
  }

  private updateCart() {
    this.cartSubject.next([...this.cartItems]);
    localStorage.setItem('app_cart', JSON.stringify(this.cartItems));
  }

  getCustomerProfile(customerId: number): Observable<any> {
    return this.http.get(`${this.baseUrl}/byId/${customerId}`);
  }

  getAddress(customerId: number): Observable<any> {
    return this.http.get(`${this.baseUrl}/${customerId}/addresses`)
  }

  // Add new address
  saveAddress(customerId: number, address: Address): Observable<any> {
    return this.http.post(`${this.baseUrl}/${customerId}/address`, address);
  }

  // Update existing address
  updateAddress(customerId: number, address: Address): Observable<any> {
    const url = `${this.baseUrl}/UpdateAddress/${customerId}/${address.addressId}`;
    return this.http.post(url, address);
  }

  getLocations(): Observable<any[]> {
    return this.http.get<any[]>('http://localhost:5164/api/Customer/locations');
  }
  
  clearCart() {
    this.cartItems = [];
    this.currentRestaurantId = 0;
    this.updateCart();
    localStorage.removeItem('active_res_id');
  }

}