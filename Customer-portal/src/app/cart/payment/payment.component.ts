import { Component, EventEmitter, Input, OnInit, Output, AfterViewInit } from '@angular/core';
import { CartService } from '../../Service/cart.service';
import { HttpClient } from '@angular/common/http';
import { CommonModule } from '@angular/common';
import { loadStripe, Stripe, StripeCardElement } from '@stripe/stripe-js';
import { NotificationService } from '../../Service/notification.service';

@Component({
  selector: 'app-payment',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './payment.component.html',
  styleUrl: './payment.component.css'
})
export class PaymentComponent implements OnInit, AfterViewInit {
  @Input() customerId!: number;
  @Input() addressId!: number;
  @Output() onPaymentComplete = new EventEmitter<number>();
  @Output() onBack = new EventEmitter<void>();

  isLoading = false;
  paymentMethod: 'COD' | 'CARD' = 'COD';
  
  private stripe: Stripe | null = null;
  private cardElement: StripeCardElement | null = null;
  private readonly STRIPE_PUBLISHABLE_KEY = 'pk_test_51SxP1HKBxPMsqNxz9NhUeCt1cMT2EVnRnDPSQj2vYDU9JVGGTgAScHr9jOhvAG8oVK9TxH5lQkolpwcXWrb3KGmw00ss4rWAIy'; 

  constructor(
    private cartService: CartService, 
    private http: HttpClient,
    private notificationService: NotificationService // Injected service
  ) { }

  async ngOnInit() {
    this.stripe = await loadStripe(this.STRIPE_PUBLISHABLE_KEY);
    this.initStripeElement();
  }

  private initStripeElement() {
    if (this.stripe) {
      const elements = this.stripe.elements();
      this.cardElement = elements.create('card', {
        hidePostalCode: true,
        style: { base: { fontSize: '16px', color: '#32325d' } }
      });
    }
  }

  ngAfterViewInit() { }

  onCardTabClick() {
    this.paymentMethod = 'CARD';
    setTimeout(() => {
      if (this.cardElement) {
        this.cardElement.mount('#card-element');
      }
    }, 400);
  }

  async confirmPayment() {
    this.isLoading = true;
    const currentItems = this.getCartItems();
    
    if (currentItems.length === 0) {
      this.notificationService.show('Cart Empty', 'Please add items to your cart.', 'warning');
      this.isLoading = false;
      return;
    }

    const orderRequest = this.prepareOrderRequest(currentItems);

    this.http.post('http://localhost:5164/api/Order/orders/create', orderRequest)
      .subscribe({
        next: async (res: any) => {
          if (res.success) {
            if (this.paymentMethod === 'CARD' && res.clientSecret) {
              await this.handleStripePayment(res.clientSecret, res.orderId);
            } else {
              this.completeOrder(res.orderId);
            }
          } else {
            this.notificationService.show('Order Failed', res.errorMessage, 'error');
            this.isLoading = false;
          }
        },
        error: () => {
          this.isLoading = false;
          this.notificationService.show('System Error', 'Could not connect to the server.', 'error');
        }
      });
  }

  private async handleStripePayment(clientSecret: string, orderId: number) {
    if (!this.stripe || !this.cardElement) return;

    const { paymentIntent, error } = await this.stripe.confirmCardPayment(clientSecret, {
      payment_method: { card: this.cardElement }
    });

    if (error) {
      // This catches "Card Declined", "Expired Card", etc.
      this.notificationService.show('Payment Error', error.message || 'Transaction declined.', 'error');
      this.isLoading = false;
    } else if (paymentIntent && paymentIntent.status === 'succeeded') {
      this.updateStatusToPaid(orderId);
    }
  }

  private updateStatusToPaid(orderId: number) {
    this.http.post(`http://localhost:5164/api/Order/update-payment-status/${orderId}`, {})
      .subscribe({
        next: () => {
          this.notificationService.show('Success', 'Order placed successfully!', 'success');
          this.completeOrder(orderId);
        },
        error: () => this.completeOrder(orderId) 
      });
  }

  private completeOrder(orderId: number) {
    this.cartService.clearCart();
    this.isLoading = false;
    this.onPaymentComplete.emit(orderId);
  }

  private getCartItems() {
    let items: any[] = [];
    this.cartService.cart$.subscribe(val => items = val).unsubscribe();
    return items;
  }

  private prepareOrderRequest(items: any[]) {
    const cartDictionary: { [key: string]: any } = {};
    items.forEach(item => {
      cartDictionary[item.id.toString()] = {
        MenuItemId: item.id, ItemName: item.name, Quantity: item.quantity, Price: item.price, KitchenNotes: item.kitchenNotes || ''
      };
    });

    return {
      CustomerId: Number(this.customerId),
      AddressId: Number(this.addressId),
      OrderRef: 'ORD-' + Math.floor(Math.random() * 1000000),
      TotalAmount: this.cartService.getSubTotal(),
      PaymentMethod: this.paymentMethod === 'COD' ? 'Cash on Delivery' : 'Credit Card',
      RestaurantId: this.cartService.getRestaurantId(),
      CartItems: JSON.stringify(cartDictionary)
    };
  }
}