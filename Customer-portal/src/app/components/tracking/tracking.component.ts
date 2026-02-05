import { Component, OnDestroy, OnInit } from '@angular/core';
import { ModernMapComponent } from "../modern-map/modern-map.component";
import { HttpClient } from '@angular/common/http';
import { ActivatedRoute } from '@angular/router';
import { CommonModule } from '@angular/common';
import { Subscription } from 'rxjs';
import { SignalRService } from '../../Service/signal-r.service';

export interface OrderTracking {
  orderId: number;
  restaurantName: string;
  orderStatus: string;
  street: string;
  area: string;
  city: string;
  emirates: string;
  country: string;
  confirmedAt?: string;
  readyAt?: string;
  deliveredAt?: string;
  pickedUpAt?: string;
  deliveryPersonName?: string;
  deliveryPersonPhone?: string;
}

@Component({
  selector: 'app-tracking',
  standalone: true,
  imports: [ModernMapComponent, CommonModule],
  templateUrl: './tracking.component.html',
  styleUrl: './tracking.component.css'
})
export class TrackingComponent implements OnInit, OnDestroy {
  order: OrderTracking | null = null;
  isLoading = true;
  private statusSub!: Subscription;

  constructor(
    private route: ActivatedRoute,
    private http: HttpClient,
    private signalR: SignalRService
  ) { }

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (id) {
      this.fetchOrderStatus(id); // Initial load via API

      // Start Real-time listening
      this.signalR.startConnection(id);

      // Subscribe to live updates from SignalR
      // Update your SignalR subscription in ngOnInit
      this.statusSub = this.signalR.orderStatusUpdate$.subscribe(update => {
        if (update && this.order && update.orderId === id) {

          this.order.orderStatus = update.status;

          // Update Driver Details if they are sent in the update
          if (update.driverName) {
            this.order.deliveryPersonName = update.driverName;
          }
          if (update.driverPhone) {
            this.order.deliveryPersonPhone = update.driverPhone;
          }

          // Existing timestamp logic
          if (update.status === 'Accepted') this.order.confirmedAt = update.time;
          else if (update.status === 'Ready') this.order.readyAt = update.time;
          else if (update.status === 'Pickedup') this.order.pickedUpAt = update.time;
          else if (update.status === 'Completed') this.order.deliveredAt = update.time;
        }
      });
    }
  }

  ngOnDestroy() {
    if (this.statusSub) this.statusSub.unsubscribe();
  }

  fetchOrderStatus(id: number) {
    this.http.get<OrderTracking>(`http://localhost:5164/api/Order/order/${id}`).subscribe({
      next: (data) => {
        this.order = data;
        this.isLoading = false;
      },
      error: (err) => {
        console.error('Error fetching order', err);
        this.isLoading = false;
      }
    });
  }

  // --- Visual Logic for 6-Stage Progress Bar ---

  isStepActive(step: string): boolean {
    const s = this.order?.orderStatus || 'Pending';

    switch (step) {
      case 'Placed':
        return true; // Always active

      case 'Preparing':
        return ['Accepted', 'Preparing', 'Ready', 'Pickedup', 'Completed'].includes(s);

      case 'Ready':
        return ['Ready', 'Pickedup', 'Completed'].includes(s);

      case 'Pickedup':
        return ['Pickedup', 'Completed'].includes(s);

      case 'OnTheWay':
        // "On The Way" is active if the Rider has picked it up or delivered it
        return ['Pickedup', 'Completed'].includes(s);

      case 'Completed':
        return s === 'Completed';

      default: return false;
    }
  }

  getStepProgress(): string {
    const s = this.order?.orderStatus || 'Pending';

    // Map backend status to progress bar percentage
    const progressMap: { [key: string]: string } = {
      'Pending': '0%',
      'Accepted': '15%',
      'Preparing': '35%',
      'Ready': '55%',
      'Pickedup': '75%',   // Covers Picked Up & On the Way
      'Completed': '100%',
      'Cancelled': '0%'
    };

    return progressMap[s] || '0%';
  }
}