import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MenuRoutingModule } from './menu-routing.module';
import { MainMenuComponent } from './main-menu/main-menu.component';
import { MenuBannerComponent } from './menu-banner/menu-banner.component';
import { MenuTabComponent } from './menu-tab/menu-tab.component';
import { FooterComponent } from "../../components/footer/footer.component";
import { FormsModule } from '@angular/forms';
import { HeaderComponent } from "../../header/header.component";



@NgModule({
  declarations: [MainMenuComponent,MenuBannerComponent,MenuTabComponent],
  imports: [
    CommonModule,
    MenuRoutingModule,
    FooterComponent,
    FormsModule,
    HeaderComponent
]
})
export class MenuModule { }
