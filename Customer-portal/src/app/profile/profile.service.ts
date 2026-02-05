import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class ProfileService {

 private apiUrl = 'http://localhost:5164/api/Customer/byId'; // Replace with your actual API

  constructor(private http: HttpClient) {}

  getUserProfile(customerId: string): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/${customerId}`);
  }
}
