import { Component, HostListener, signal, ViewEncapsulation, NgZone, OnInit } from '@angular/core';
import { CartService } from '../Service/cart.service';
import { AuthService } from '../Service/auth.service';
import { CommonModule } from '@angular/common';
import { CategoriesComponent } from '../components/categories/categories.component';
import { FeaturedRestaurantsComponent } from '../components/featured-restaurants/featured-restaurants.component';
import { FooterComponent } from '../components/footer/footer.component';
import { HomeHeroComponent } from '../components/home-hero/home-hero.component';
import { HeaderComponent } from '../header/header.component';
import { RestaurantService } from '../Service/restaurant.service';



@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, HomeHeroComponent, HeaderComponent, CategoriesComponent, FeaturedRestaurantsComponent, FooterComponent],
  templateUrl: './home.component.html',
  styleUrl: './home.component.css',
  encapsulation: ViewEncapsulation.None
})
export class HomeComponent implements OnInit {
  isInitialLoading = signal(true);
  savedAddresses: any[] = [];
  selectedLocation: string = 'Select Location';
  isSearchMode = false;


  constructor(
    private cartService: CartService,
    private authService: AuthService,
    private ngZone: NgZone,
    private restaurantService:RestaurantService
  ) {
    setTimeout(() => {
      this.isInitialLoading.set(false);
    }, 3000);
  }

  ngOnInit(): void {
  
    // Load addresses for the home component modal
    this.authService.currentUser$.subscribe(user => {
      if (user?.id) {
        this.cartService.getAddress(user.id).subscribe(address => {
          this.savedAddresses = address;
        });
      }
    });
    this.restaurantService.searchActive$.subscribe(active => {
    this.isSearchMode = active;
    
    if(active) {
       // Optional: Smoothly scroll down to the restaurant list
       document.getElementById('featured-section')?.scrollIntoView({ behavior: 'smooth' });
    }
  });
  }

  selectSavedAddress(addr: any) {
    this.selectedLocation = `${addr.addressLine1 || addr.street}, ${addr.city}`;
  }

  useCurrentLocation() {
    if (navigator.geolocation) {
      this.selectedLocation = "Locating...";
      navigator.geolocation.getCurrentPosition((position) => {
        const lat = position.coords.latitude;
        const lng = position.coords.longitude;

        fetch(`https://nominatim.openstreetmap.org/reverse?format=json&lat=${lat}&lon=${lng}`)
          .then(res => res.json())
          .then(data => {
            this.ngZone.run(() => {
              this.selectedLocation = data.address.suburb || data.address.city || data.display_name;
              const closeBtn = document.querySelector('#location .btn-close') as HTMLElement;
              closeBtn?.click();
            });
          });
      }, () => {
        this.ngZone.run(() => {
          alert("Location access denied.");
          this.selectedLocation = "Select Location";
        });
      });
    }
  }


 
}