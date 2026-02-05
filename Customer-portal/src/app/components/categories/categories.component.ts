import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { CUSTOM_ELEMENTS_SCHEMA } from '@angular/core';
import { register as registerSwiper } from 'swiper/element/bundle';
import { Category } from '../../Model/Response/Category.model';
import { CategoryService } from '../../Service/category.service';
import { DataFilterService } from '../../Service/data-filter.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-categories',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './categories.component.html',
  styleUrl: './categories.component.css',
  schemas: [CUSTOM_ELEMENTS_SCHEMA],
})
export class CategoriesComponent implements OnInit {
  categories: Category[] = [];
  isLoading = true;
  error: string | null = null;
  constructor(private categoryService: CategoryService,private filterService:DataFilterService,private router:Router) {
    registerSwiper();
  }
  ngOnInit(): void {
    this.loadCategories();
  }

  private loadCategories(): void {
    this.categoryService.getCategories().subscribe({
      next: (data) => {
        const uniqueData = Array.from(
          new Map(data.map((item) => [item.categoryName, item])).values(),
        );
        this.categories = uniqueData;
        this.isLoading = false;
      },
      error: (err) => {
        console.error('Failed to load categories', err);
        this.error = 'Failed to load categories';
        this.isLoading = false;
      },
    });
  }

  onCategoryClick(categoryName:string):void{
    this.filterService.setCategory(categoryName);
    this.router.navigate(['/restaurant-listing']);
  }
}
