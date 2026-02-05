import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class DataFilterService {

  private selectedCategorySource=new BehaviorSubject<string>('');
  selectedCategory$=this.selectedCategorySource.asObservable();

  setCategory(categoryName:string)
  {
    this.selectedCategorySource.next(categoryName);
  }
}
