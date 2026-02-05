import { isPlatformBrowser } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Inject, Injectable, PLATFORM_ID } from '@angular/core';
import { BehaviorSubject, Observable, tap } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class AuthService {

 private apiUrl = 'http://localhost:5164/api/customer';
  
  // Track login status across the whole app
  private currentUserSubject = new BehaviorSubject<any>(null);
  public currentUser$ = this.currentUserSubject.asObservable();
  

  constructor(private http: HttpClient,@Inject(PLATFORM_ID) private platformId: Object) {
    // Check if user is already logged in from a previous session

    if (isPlatformBrowser(this.platformId)) {
       const savedUser = localStorage.getItem('customer_data');
    if (savedUser) {
      this.currentUserSubject.next(JSON.parse(savedUser));
    }
    }

   
  }

  // Login Method
  login(credentials: { email: string; passwordHash: string }): Observable<any> {
    return this.http.post(`${this.apiUrl}/login`, credentials).pipe(
      tap((res: any) => {
        if (res.success) {
          this.handleAuthSuccess(res);
        }
      })
    );
  }

  // Register Method
  register(userData: { fullName: string; email: string; passwordHash: string }): Observable<any> {
    return this.http.post(`${this.apiUrl}/register`, userData).pipe(
      tap((res: any) => {
        if (res.success) {
          // You can auto-login after register or redirect to login tab
        }
      })
    );
  }

  private handleAuthSuccess(res: any) {
    const user = {
      id: res.customerId,
      name: res.fullName
    };
    localStorage.setItem('customer_data', JSON.stringify(user));
    this.currentUserSubject.next(user);
  }

  logout() {
    localStorage.removeItem('customer_data');
    this.currentUserSubject.next(null);
  }
 getUserId(): number | null {
  if (isPlatformBrowser(this.platformId)) {
    const data = localStorage.getItem('customer_data');
    if (data) {
      const user = JSON.parse(data);
      return user.id; // Returns the customerId stored during handleAuthSuccess
    }
  }
  return null;
}
}
