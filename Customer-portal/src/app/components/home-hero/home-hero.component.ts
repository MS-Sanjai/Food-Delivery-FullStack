import { Component } from '@angular/core';
import { RestaurantService } from '../../Service/restaurant.service';

@Component({
  selector: 'app-home-hero',
  standalone: true,
  imports: [],
  templateUrl: './home-hero.component.html',
  styleUrl: './home-hero.component.css'
})
export class HomeHeroComponent {
constructor(public restaurantService: RestaurantService) { }

// home-hero.component.ts
onSearch(term: string) {
  this.restaurantService.changeSearchTerm(term);

  // AUTOMATIC RESET: If the search bar is empty, show categories again
  if (!term.trim()) {
    this.restaurantService.setSearchActive(false);
  }
}

onSearchClick(term: string) {
  if (term.trim()) {
    this.restaurantService.changeSearchTerm(term);
    this.restaurantService.setSearchActive(true);

    // Scroll to results
    const element = document.getElementById('featured-section');
    if (element) {
      element.scrollIntoView({ behavior: 'smooth', block: 'start' });
    }
  }
}

}
