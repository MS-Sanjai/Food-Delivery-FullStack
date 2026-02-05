import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RestaurantListingRoutingModule } from './restaurant-listing-routing.module';
import { MainRestaurantListingComponent } from './main-restaurant-listing/main-restaurant-listing.component';
import { FooterComponent } from '../components/footer/footer.component';
import { RestaurantListingComponent } from './restaurant-listing/restaurant-listing.component';
import { HeaderComponent } from "../header/header.component";

@NgModule({
  declarations: [
        MainRestaurantListingComponent,
    RestaurantListingComponent,
  ],
  imports: [CommonModule, RestaurantListingRoutingModule, FooterComponent, HeaderComponent],
})
export class RestaurantListingModule {}
