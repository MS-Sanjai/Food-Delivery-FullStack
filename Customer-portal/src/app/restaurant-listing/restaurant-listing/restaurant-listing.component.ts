import { Component, OnInit } from '@angular/core';
import { DataFilterService } from '../../Service/data-filter.service';
import { Restaurant, RestaurantService } from '../../Service/restaurant.service';
import { MenuService } from '../../Menu-Module/menu/menu.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-restaurant-listing',
  standalone: false,
  templateUrl: './restaurant-listing.component.html',
  styleUrl: './restaurant-listing.component.css'
})
export class RestaurantListingComponent implements OnInit {
restaurants: any[] = [];
  filteredRestaurants: any[] = [];
  selectedCategory: string = '';
  activeTab: string = 'all'; // Default tab

  constructor(
    private filterService: DataFilterService,
    private restaurantService: RestaurantService,
    private menuService:MenuService,
    private router:Router
  ) {}

  ngOnInit(): void {
    // 1. Get the category name from the service
    this.filterService.selectedCategory$.subscribe(category => {
      this.selectedCategory = category;
      this.loadRestaurants(category);
    });
  }

  loadRestaurants(category: string): void {
    this.restaurantService.getRestaurantsByCategory(category).subscribe({
      next: (data) => {
        this.restaurants = data;
        this.filteredRestaurants = data; // Initially show all for that category
      },
      error: (err) => console.error('Error fetching restaurants', err)
    });
  }

  // 2. Filter logic for the Tabs
  filterBy(type: string): void {
    this.activeTab = type;
    if (type === 'all') {
      this.filteredRestaurants = this.restaurants;
    } else if (type === 'Veg' || type === 'Non-Veg') {
      this.filteredRestaurants = this.restaurants.filter(res => res.itemType === type);
    } else if (type === 'Fast Delivery') {
      // Logic for fast delivery (e.g., special offer exists or specific flag)
      this.filteredRestaurants = this.restaurants.filter(res => res.specialOffer !== null);
    }
  }
  openMenu(restaurant:Restaurant)
    {
      // console.log('Clicked restaurant ID:', restaurantId);
      this.menuService.setRestaurant(restaurant)
     this.router.navigate(['/menu', restaurant.restaurantId]);
    }
}
