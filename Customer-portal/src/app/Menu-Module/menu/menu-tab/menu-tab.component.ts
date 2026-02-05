import { AfterViewInit, Component, ElementRef, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { Subscription } from 'rxjs';
import { MenuService } from '../menu.service';
import { CartService } from '../../../Service/cart.service';
import { MenuItem } from '../../../Service/restaurant.service';
import { Router } from '@angular/router';

declare var bootstrap: any;

@Component({
  selector: 'app-menu-tab',
  standalone: false,
  templateUrl: './menu-tab.component.html',
  styleUrl: './menu-tab.component.css'
})
export class MenuTabComponent implements OnInit, AfterViewInit, OnDestroy {
  @ViewChild('scrollContainer') scrollContainer!: ElementRef<HTMLDivElement>;

  restaurant: any = null;
  filteredCategories: any[] = [];
  menuItems: MenuItem[] = [];
  private subscriptions = new Subscription();
  selectedItem: any | null = null;
  selectedPrice: number = 0;
  selectedSizeName: string = 'Medium';
  selectedNotes: string[] = [];
  manualNote: string = '';

  constructor(private menuState: MenuService, private cartService: CartService, private router: Router) { }

  ngOnInit() {
    this.subscriptions.add(
      this.menuState.restaurant$.subscribe(res => {
        if (res) {
          this.restaurant = res;
          this.cartService.setRestaurantId(res.restaurantId);
          this.loadData(res.restaurantId);
        }
      })
    );
  }

  ngAfterViewInit() { }

  ngOnDestroy() {
    this.subscriptions.unsubscribe();
  }

  private loadData(restaurantId: number) {
    // Fetch Categories
    this.subscriptions.add(
      this.menuState.getCategories().subscribe(cats => {
        this.filteredCategories = cats.filter(c => c.restaurantId === restaurantId);
      })
    );

    // Fetch Menu Items
    this.subscriptions.add(
      this.menuState.getMenuItems(restaurantId).subscribe(items => {
        this.menuItems = items;
      })
    );
  }

  getItemsByCategory(categoryName: string): any[] {
    return this.menuItems.filter(item => item.menuCategory === categoryName);
  }

  // Unified Scroll Logic
  scrollToCategory(event: Event, categoryId: number) {
    event.preventDefault();
    this.performScroll(`item-${categoryId}`);
  }

  scrollToItem(event: Event, menuItemId: number) {
    event.preventDefault();
    this.performScroll(`dish-${menuItemId}`);
  }
  openCustomization(item: any) {
    this.selectedItem = item;
    this.selectedNotes = []; // Reset for new item
    this.manualNote = '';    // Reset for new item
    this.selectedPrice = item.priceMedium; // Default selection

    const modalElement = document.getElementById('customized');
    const modal = new bootstrap.Modal(modalElement);
    modal.show();
  }
  toggleNote(note: string) {
    const index = this.selectedNotes.indexOf(note);
    if (index > -1) {
      this.selectedNotes.splice(index, 1); // Unselect
    } else {
      this.selectedNotes.push(note); // Select
    }
  }
  private performScroll(elementId: string) {
    const targetElement = document.getElementById(elementId);
    const container = this.scrollContainer?.nativeElement;

    if (targetElement && container) {
      const containerTop = container.getBoundingClientRect().top;
      const targetTop = targetElement.getBoundingClientRect().top;
      const scrollPos = container.scrollTop + (targetTop - containerTop) - 10;

      container.scrollTo({
        top: scrollPos,
        behavior: 'smooth'
      });
    }
  }

  onSizeSelect(price: number, size: string) {
    this.selectedPrice = price;
    this.selectedSizeName = size;
  }

  confirmAdd() {
    if (this.selectedItem) {
      const price = this.selectedPrice || this.selectedItem.priceMedium;

      // Combine Default Notes + Manual Note
      const combinedNotes = [
        ...this.selectedNotes,
        this.manualNote.trim()
      ].filter(n => n !== '').join(', ');

      // Pass combinedNotes to your CartService
      this.cartService.addToCart(
        this.selectedItem,
        this.selectedSizeName,
        price,
        combinedNotes
      );
    }
  }

  // Cart Helper Methods for the Sidebar
  get cart$() { return this.cartService.cart$; }
  get subTotal() { return this.cartService.getSubTotal(); }
  changeQty(id: number, size: string, notes: string, delta: number) {

    this.cartService.updateQuantity(id, size, notes, delta);
  }
  goToCheckout() {
    // You can perform a final check here
    if (this.cartService.getSubTotal() > 0) {
      this.router.navigate(['/cart']); // Navigate to your CartModule route
    }
  }
}



