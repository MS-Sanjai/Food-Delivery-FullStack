import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ProfileRoutingModule } from './profile-routing.module';
import { MainprofileComponent } from './mainprofile/mainprofile.component';
import { HeaderComponent } from "../header/header.component";
import { FooterComponent } from "../components/footer/footer.component";
import { ProfileComponent } from './profile/profile.component';
import { RouterModule } from '@angular/router';


@NgModule({
  declarations: [],
  imports: [
    CommonModule,
    ProfileRoutingModule,
    HeaderComponent,
    FooterComponent,
    RouterModule
]
})
export class ProfileModule { }
