import { Injectable, NgZone } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

declare var $: any;

@Injectable({
  providedIn: 'root'
})
export class SignalRService {
  private hubProxy: any;
  
  // 1. UPDATE: Add driverName and driverPhone to the BehaviorSubject type
  public orderStatusUpdate$ = new BehaviorSubject<{
    orderId: number, 
    status: string, 
    time: string,
    driverName?: string,
    driverPhone?: string
  } | null>(null);

  constructor(private zone: NgZone) {}

  public startConnection(orderId: number) {
    $.connection.hub.url = "https://localhost:44316/signalr";
    const orderHub = $.connection.orderHub;

    // 2. UPDATE: Accept driverName and driverPhone from the server
    orderHub.client.orderStatusChanged = (id: number, status: string, time: string, driverName: string, driverPhone: string) => {
        this.zone.run(() => {
            console.log(`Live Update: ${status} for Order #${id}. Driver: ${driverName}`);
            
            // 3. UPDATE: Push the driver details to the UI components
            this.orderStatusUpdate$.next({ 
              orderId: id, 
              status, 
              time: time,
              driverName: driverName,
              driverPhone: driverPhone
            });
        });
    };

    $.connection.hub.start()
        .done(() => {
            orderHub.server.joinOrderGroup(orderId);
        })
        .fail((err: any) => console.error('SignalR Error:', err));
  }
}