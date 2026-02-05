import { Component, OnInit, AfterViewInit, ViewChild, ElementRef } from '@angular/core';
import { MenuService } from '../menu.service';

@Component({
  selector: 'app-menu-banner',
  standalone: false,
  templateUrl: './menu-banner.component.html',
  styleUrls: ['./menu-banner.component.css']
})
export class MenuBannerComponent implements OnInit {

  restaurant: any | null = null;
  filteredCategories: any[] = [];
  menuItems: any[] = [];


  constructor(private menuState: MenuService) { }

  ngOnInit(): void {
    this.menuState.restaurant$.subscribe(res => {
      if (res) {
        this.restaurant = res;

      }
    })

  }

  getItemsByCategory(categoryName: string): any[] {
    return this.menuItems.filter(item => item.menuCategory === categoryName);
  }
}