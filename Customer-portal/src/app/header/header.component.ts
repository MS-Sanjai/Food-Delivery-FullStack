import { Component, NgZone, OnInit } from '@angular/core';
import { Observable } from 'rxjs';
import { AuthService } from '../Service/auth.service';
import { CartItem, CartService } from '../Service/cart.service';
import { CommonModule } from '@angular/common';
import { Router, RouterLink } from '@angular/router';

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './header.component.html',
  styleUrl: './header.component.css'
})
export class HeaderComponent implements OnInit {

  currentUser$: Observable<any>;
  cartItems$: Observable<CartItem[]>;
  cartTotal: number = 0;
  cartCount: number = 0;
  savedAddresses: any[] = [];
  selectedLocation: string = 'Select Location';

  constructor(
    private authService: AuthService,
    private cartService: CartService,
    private router: Router,
    private ngZone: NgZone
  ) {
    this.currentUser$ = this.authService.currentUser$;
    this.cartItems$ = this.cartService.cart$;
  }

  ngOnInit(): void {
    // Subscribe to cart changes to update count and total price
    this.cartItems$.subscribe(items => {
      this.cartCount = items.length;
      this.cartTotal = this.cartService.getSubTotal();
    });
    this.currentUser$.subscribe(user => {
      if (user?.id) {
        this.cartService.getAddress(user.id).subscribe(address => {
          this.savedAddresses = address
        })
      }
    })
  }

  logout() {
    this.authService.logout();
    window.location.reload(); // Refresh to reset all states
  }
  selectSavedAddress(addr: any) {
    this.selectedLocation = `${addr.addressLine1}, ${addr.city}`;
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
  MoveToCart(): void {
    this.router.navigate(['/cart'])
  }
}
