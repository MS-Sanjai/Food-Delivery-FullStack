import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { RestaurantService } from '../../../Service/restaurant.service';

@Component({
  selector: 'app-main-menu',
  standalone: false,
  templateUrl: './main-menu.component.html',
  styleUrl: './main-menu.component.css',
})
export class MainMenuComponent implements OnInit {
  restaurantId!: number;
  constructor(
    private route: ActivatedRoute,
    private service: RestaurantService,
  ) { }

  ngOnInit(): void {
    this.route.paramMap.subscribe((params) => {
      this.restaurantId = Number(params.get('restaurantId'));
      this.loadRestaurant();
    });
  }

  loadRestaurant(): void {
    this.service.getRestaurantMenu(this.restaurantId).subscribe({
      next: (res) => { },
      error: (err) => {
        console.error('API ERROR:', err);
      },
    });
  }
}
