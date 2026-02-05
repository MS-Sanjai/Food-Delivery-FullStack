import { Location } from '@angular/common';
import { Component } from '@angular/core';

@Component({
  selector: 'app-main-cart',
  standalone: false,
  templateUrl: './main-cart.component.html',
  styleUrl: './main-cart.component.css'
})
export class MainCartComponent {


  constructor(private location: Location) { }



  goBack(): void {
    this.location.back();
  }
}
