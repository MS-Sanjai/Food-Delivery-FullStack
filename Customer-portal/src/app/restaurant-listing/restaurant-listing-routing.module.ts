import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { MainRestaurantListingComponent } from './main-restaurant-listing/main-restaurant-listing.component';

const routes: Routes = [
  {
    path:'',
    component:MainRestaurantListingComponent
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class RestaurantListingRoutingModule { }
