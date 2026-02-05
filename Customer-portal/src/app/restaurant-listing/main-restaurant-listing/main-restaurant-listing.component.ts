import { Component } from '@angular/core';
import { Location } from '@angular/common';

@Component({
  selector: 'app-main-restaurant-listing',
  standalone: false,
  templateUrl: './main-restaurant-listing.component.html',
  styleUrl: './main-restaurant-listing.component.css'
})
export class MainRestaurantListingComponent {


  constructor(private location:Location)
  {

  }
  goback():void{
    this.location.back();
  }
}
