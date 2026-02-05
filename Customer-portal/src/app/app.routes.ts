import { Routes } from '@angular/router';
import { HomeComponent } from './home/home.component';
import { TrackingComponent } from './components/tracking/tracking.component';
import { MainprofileComponent } from './profile/mainprofile/mainprofile.component';
import { ProfileComponent } from './profile/profile/profile.component';
import { MyOrderComponent } from './profile/my-order/my-order.component';
import { AddressComponent } from './cart/address/address.component';

export const routes: Routes = [
{
    path:'',
    component:HomeComponent
},
{
    path:"menu/:restaurantId",
    loadChildren:()=>import('./Menu-Module/menu/menu.module').then(m=>m.MenuModule)
    
},
{
    path:"restaurant-listing",
    loadChildren:()=>import("./restaurant-listing/restaurant-listing.module").then(m=>m.RestaurantListingModule)
},
{
    path:'cart',
    loadChildren:()=>import("./cart/cart.module").then(m=>m.CartModule)
},
{
    path:'track/:id',
    component:TrackingComponent
},
{
    path:'profile',
    component:MainprofileComponent,
    children:[
        {
            path:'',
            component:ProfileComponent
        },
        {
            path:'orders',
            component:MyOrderComponent
        },
        {
            path:'saved-address',
            component:AddressComponent
        }
    ]
}

];
