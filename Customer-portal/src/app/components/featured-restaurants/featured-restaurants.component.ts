import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { Restaurant, RestaurantService } from '../../Service/restaurant.service';
import { MenuService } from '../../Menu-Module/menu/menu.service';

@Component({
  selector: 'app-featured-restaurants',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './featured-restaurants.component.html',
  styleUrl: './featured-restaurants.component.css'
})

export class FeaturedRestaurantsComponent implements OnInit {
  allRestaurants: Restaurant[] = []; 
  filteredRestaurants: Restaurant[] = []; 
  activeTab: string = 'Fast Delivery'; 
  isLoading = true;
  currentSearchTerm: string = ''; // Keep track of search locally

  constructor(
    public restaurantService: RestaurantService,
    private router: Router,
    private menuService: MenuService
  ) { }

  ngOnInit(): void {
    this.loadAllFeatured();

    // 1. Listen for search changes from the Shared Service
    this.restaurantService.currentSearchTerm.subscribe(term => {
      this.currentSearchTerm = term;
      this.applyCombinedFilters();
    });
  }

  loadAllFeatured(): void {
    this.restaurantService.getRestaurant().subscribe({
      next: (data) => {
        this.allRestaurants = data;
        this.applyCombinedFilters(); // Apply filters once data arrives
        this.isLoading = false;
      },
      error: () => this.isLoading = false
    });
  }

  // 2. Change filterBy to update the tab and refresh results
  filterBy(tab: string): void {
    this.activeTab = tab;
    this.applyCombinedFilters();
  }

  // 3. New Helper Method to handle both Tab + Search at the same time
  applyCombinedFilters(): void {
    // Start with the full list
    let results = this.allRestaurants;

    // First: Filter by Tab (Veg / Non-Veg / Fast Delivery)
    if (this.activeTab === 'Fast Delivery') {
      results = results.filter(res => res.specialOffer != null);
    } else {
      results = results.filter(res => res.itemType === this.activeTab);
    }

    // Second: Filter by Search Term
    if (this.currentSearchTerm.trim()) {
      results = results.filter(res =>
        res.restaurantName.toLowerCase().includes(this.currentSearchTerm.toLowerCase())
      );
    }

    this.filteredRestaurants = results;
  }

  openMenu(restaurant: any): void {
    this.menuService.setRestaurant(restaurant);
    this.router.navigate(['/menu', restaurant.restaurantId]);
  }
}