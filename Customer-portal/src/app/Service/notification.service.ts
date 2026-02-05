import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

export interface NotificationData {
  title: string;
  message: string;
  type: 'success' | 'error' | 'warning';
}

@Injectable({ providedIn: 'root' })
export class NotificationService {
  private notificationSource = new BehaviorSubject<NotificationData | null>(null);
  notification$ = this.notificationSource.asObservable();

  show(title: string, message: string, type: 'success' | 'error' | 'warning' = 'success') {
    this.notificationSource.next({ title, message, type });
  }
}