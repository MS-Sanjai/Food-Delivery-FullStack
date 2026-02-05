import { Component, EventEmitter, Inject, Input, OnInit, Output, PLATFORM_ID } from '@angular/core';
import { Address, CartService } from '../../Service/cart.service';
import { FormsModule } from '@angular/forms';
import { CommonModule, isPlatformBrowser } from '@angular/common';
import { AuthService } from '../../Service/auth.service';

@Component({
  selector: 'app-address',
  standalone: true,
  imports: [FormsModule, CommonModule],
  templateUrl: './address.component.html',
  styleUrl: './address.component.css'
})
export class AddressComponent implements OnInit {
  customerData: any = null;
  selectedAddressId: number | null = null;
  private _internalCustomerId: number | null = null;
  locationData: any = null;

  @Input() set customerId(value: number | null) {
    if (value) {
      this._internalCustomerId = value;
      this.fetchAddressData(value);
    }
  }
  
 
  @Output() onAddressSelected = new EventEmitter<number>();

  addressForm: Address = this.getEmptyAddress();

  constructor(private addressService: CartService, @Inject(PLATFORM_ID) private platformId: Object, private authService: AuthService) { }

  ngOnInit() {
    this.loadLocations();
    this.authService.currentUser$.subscribe(user => {
      if (user?.id) {
        this._internalCustomerId = user.id;
        this.fetchAddressData(user.id);
      }
    });
  }

  closeModal() {
    const closeBtn = document.querySelector('#address-modal .btn-close') as HTMLElement;
    closeBtn?.click();
  }

  getEmptyAddress(): Address {
    return { flatNo: '', street: '', area: '', emiratesId: 0, countryId: 1 };
  }

  fetchAddressData(id: number) {
    this.addressService.getAddress(id).subscribe({
      next: (res) => {
        // Logic to handle different possible return structures
        if (res && res.address) {
          this.customerData = res;
        } else if (Array.isArray(res)) {
          // If API returns just an array of addresses
          this.customerData = { address: res };
        } else {
          // Fallback for empty state
          this.customerData = { address: [] };
        }

        console.log("Updated Customer Data:", this.customerData);
      },
      error: (err) => {
        console.error("Error fetching address:", err);
        this.customerData = { address: [] };
      }
    });
  }
  loadLocations() {
    this.addressService.getLocations().subscribe(res => {
      // Find UAE (CountryId 1) from the array
      this.locationData = res.find(c => c.countryId === 1);
    });
  }
  openAdd() {
    this.addressForm = this.getEmptyAddress();
  }

  openEdit(addr: Address) {
    this.addressForm = { ...addr };
  }

  onSubmit() {
    let id: number | null = this._internalCustomerId;

    if (isPlatformBrowser(this.platformId)) {
      id = id || Number(localStorage.getItem('user_id'));
    }

    if (!id || id === 0) {
      alert("User session not found. Please login again.");
      return;
    }

    // Required Field Validation
    if (!this.addressForm.emiratesId || !this.addressForm.countryId) {
      alert("Please select an Emirate and ensure Country is set.");
      return;
    }

    if (this.addressForm.addressId) {
      // This calls the "Insert New & Deactivate Old" logic on the backend
      this.addressService.updateAddress(id, this.addressForm).subscribe({
        next: () => {
          this.fetchAddressData(id!);
          alert("Address updated successfully!");
        },
        error: (err) => console.error("Update failed", err)
      });
    } else {
      // Standard New Address Insert
      this.addressService.saveAddress(id, this.addressForm).subscribe({
        next: () => {
          this.fetchAddressData(id!);
          alert("New address added!");
        },
        error: (err) => console.error("Save failed", err)
      });
    }
  }

  selectForDelivery(id: number) {
    this.selectedAddressId = id;

    // Find the full address object to send to the parent for the sidebar summary
    const selectedAddr = this.customerData.address.find((a: any) => a.addressId === id);

    // Emit the data to the parent
    this.onAddressSelected.emit(selectedAddr);
  }
}
