import { Component, OnInit } from '@angular/core';
import { AuthService } from '../../Service/auth.service';
import { OrderService } from '../../Service/order.service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-my-order',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './my-order.component.html',
  styleUrl: './my-order.component.css'
})
export class MyOrderComponent implements OnInit {
  orders: any[] = [];
  loading: boolean = true;
  selectedOrder: any = null; // <--- Add this

  constructor(private orderService: OrderService, private authService: AuthService) { }

  ngOnInit(): void {
    this.authService.currentUser$.subscribe(user => {
      if (user?.id) {
        this.orderService.getCustomerOrders(user.id).subscribe(res => {
          this.orders = res;
          console.log("order details", res);
          this.loading = false;
        });
      }
    });
  }

  // <--- Add this function
  viewDetails(orderId: number): void {
    this.orderService.GetOrderResponse(orderId).subscribe({
      next: (res) => {
        this.selectedOrder = res;
        console.log("Order Details Loaded:", res);
      },
      error: (err) => console.error("Could not load order details", err)
    });
  }
}