import { Component } from '@angular/core';
import { CommonModule, Location } from '@angular/common';
import { RouterModule, RouterOutlet } from "@angular/router";
import { FooterComponent } from "../../components/footer/footer.component";
import { HeaderComponent } from "../../header/header.component";
import { Observable } from 'rxjs';
import { AuthService } from '../../Service/auth.service';

@Component({
  selector: 'app-mainprofile',
  standalone: true,
  imports: [RouterOutlet, FooterComponent, HeaderComponent, CommonModule, RouterModule],
  templateUrl: './mainprofile.component.html',
  styleUrl: './mainprofile.component.css'
})
export class MainprofileComponent {
  currentUser$: Observable<any>;

  constructor(private location: Location, private authService: AuthService) {
    this.currentUser$ = this.authService.currentUser$;
  }
  logout() {
    this.authService.logout();
    // Redirect to home or login after logout
    window.location.href = '/index';
  }
  goBack(): void {
    this.location.back();
  }
}
