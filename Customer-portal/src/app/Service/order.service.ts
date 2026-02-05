import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class OrderService {
private apiUrl = 'http://localhost:5164/api/Order/orders/create';
private baseUrl='http://localhost:5164/api';

  constructor(private http: HttpClient) {}

  createOrder(orderData: any): Observable<any> {
    return this.http.post(this.apiUrl, orderData);
  }
getCustomerOrders(customerId: number): Observable<any[]> {
  return this.http.get<any[]>(`${this.baseUrl}/Order/customer/${customerId}`);
}
GetOrderResponse(orderId: number): Observable<any> {
  return this.http.get<any>(`${this.baseUrl}/Order/order/${orderId}`);
}
}
