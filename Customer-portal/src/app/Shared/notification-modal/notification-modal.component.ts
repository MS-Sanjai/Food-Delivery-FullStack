import { Component, OnInit } from '@angular/core';
import { NotificationService, NotificationData } from '../../Service/notification.service';
import { CommonModule } from '@angular/common';
declare var bootstrap: any;

@Component({
  selector: 'app-notification-modal',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './notification-modal.component.html'
})
export class NotificationModalComponent implements OnInit {
  data: NotificationData | null = null;

  constructor(private notificationService: NotificationService) {}

  ngOnInit() {
    this.notificationService.notification$.subscribe(notif => {
      if (notif) {
        this.data = notif;
        const modalElement = document.getElementById('commonNotificationModal');
        const modal = new bootstrap.Modal(modalElement);
        modal.show();
      }
    });
  }
}