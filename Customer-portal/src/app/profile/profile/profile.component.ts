import { Component, OnInit } from '@angular/core';
import { Observable, of, switchMap } from 'rxjs';
import { AuthService } from '../../Service/auth.service';
import { ProfileService } from '../profile.service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-profile',
  standalone: true,
  imports:[CommonModule],
  templateUrl: './profile.component.html',
  styleUrl: './profile.component.css'
})
export class ProfileComponent implements OnInit {
userProfile$: Observable<any> = of(null);

  constructor(
    private authService: AuthService,
    private profileService: ProfileService
  ) {}

  ngOnInit(): void {
    // Pipe the currentUser to get the ID, then switch to the API call
    this.userProfile$ = this.authService.currentUser$.pipe(
      switchMap(user => {
        if (user && user.id) {
          return this.profileService.getUserProfile(user.id);
        }
        return of(null);
      })
    );
  }
}
