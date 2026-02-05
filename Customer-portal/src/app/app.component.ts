import { Component } from '@angular/core';
import { HomeComponent } from "./home/home.component";
import { HeaderComponent } from "./header/header.component";
import { RouterOutlet } from '@angular/router';
import { NotificationModalComponent } from "./Shared/notification-modal/notification-modal.component";


@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, NotificationModalComponent],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent {
  title = 'Customer-portal';
}
