import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable } from 'rxjs';
import { HttpClient } from '@angular/common/http';


@Injectable({
  providedIn: 'root'
})
export class MenuService {
private restaurantSource = new BehaviorSubject<any | null>(null);
  restaurant$ = this.restaurantSource.asObservable();

  constructor(private http: HttpClient) {}

  setRestaurant(restaurant: any) {
    this.restaurantSource.next(restaurant);
  }

  getCategories(): Observable<any[]> {
    return this.http.get<any[]>('http://localhost:5164/api/Customer/Categories');
  }

  getMenuItems(restaurantId: number): Observable<any[]> {
    return this.http.get<any[]>(`http://localhost:5164/api/Restaurant/menuItems/${restaurantId}`);
  }
}
