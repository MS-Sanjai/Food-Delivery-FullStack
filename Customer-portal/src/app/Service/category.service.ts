import { Injectable } from '@angular/core';
import { environment } from '../EnivormentURL/environment';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Category } from '../Model/Response/Category.model';

@Injectable({
  providedIn: 'root'
})
export class CategoryService {

private apiUrl = 'http://localhost:5164/api/Customer/Categories';
  constructor(private httpClient:HttpClient)
  {
    
  }
  getCategories():Observable<Category[]>
    { 
      return this.httpClient.get<Category[]>(this.apiUrl);
    }
}
