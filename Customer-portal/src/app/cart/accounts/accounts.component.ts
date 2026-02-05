import { Component, OnInit } from '@angular/core';
import { AuthService } from '../../Service/auth.service';
import { ActivatedRoute, Router } from '@angular/router';
import { NotificationService } from '../../Service/notification.service';
declare var bootstrap: any;

@Component({
  selector: 'app-accounts',
  standalone: false,
  templateUrl: './accounts.component.html',
  styleUrl: './accounts.component.css',
})
export class AccountsComponent implements OnInit {

  activeTab: 'signin' | 'signup' = 'signin';
  currentStep: number = 1;
  loggedInCustomerId: number = 0;
  selectedAddress: any = null;
  selectedAddressData: any = null;
  finalOrderId!: number;

  constructor(
              private authService: AuthService, 
              private route: ActivatedRoute, 
              private router: Router,
              private notification:NotificationService) { }

  ngOnInit(): void {
    this.route.queryParams.subscribe(params => {
      if (params['auth']) {
        this.openAuthModal(params['auth']);
      }
    });
    this.authService.currentUser$.subscribe(user => {
      if (user && user.id) {
        this.loggedInCustomerId = user.id;
        this.currentStep = 2;
      }
      else {
        this.currentStep = 1;
      }
    }
    )
  }
  openAuthModal(mode: 'signin' | 'signup') {
    this.activeTab = mode;
    const modalElement = document.getElementById('authModal');
    const modal = new bootstrap.Modal(modalElement);
    modal.show();
  }
  handleAddressSelection(address: any) {
    this.selectedAddressData = address;
    this.currentStep = 3;
    window.scrollTo(0, 0);
  }
  handleSuccess(id: number) {
    // Close modal and move to "Address" step
    const modalElement = document.getElementById('authModal');
    const modal = bootstrap.Modal.getInstance(modalElement);
    if (modal) {
      modal.hide();
    }
    
    this.currentStep = 2;
    this.loggedInCustomerId = id;

    // Logic to update the progress bar to "Address" goes here
  }
  handleOrderSuccess(orderId: number) {
    this.finalOrderId = orderId;
    this.currentStep = 4; 
    window.scrollTo(0, 0);
  }
  trackOrder(): void {
    this.router.navigate(['/track', this.finalOrderId]);
  }
}
