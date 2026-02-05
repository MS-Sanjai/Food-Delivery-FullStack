import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { CartRoutingModule } from './cart-routing.module';
import { MainCartComponent } from './main-cart/main-cart.component';
import { AccountsComponent } from './accounts/accounts.component';
import { SignInFormComponent } from "./sign-in-form/sign-in-form.component";
import { SignUpFormComponent } from "./sign-up-form/sign-up-form.component";
import { AddressComponent } from "./address/address.component";
import { FooterComponent } from "../components/footer/footer.component";
import { PaymentComponent } from "./payment/payment.component";
import { HeaderComponent } from "../header/header.component";


@NgModule({
  declarations: [MainCartComponent,AccountsComponent],
  imports: [
    CommonModule,
    CartRoutingModule,
    FormsModule,
    SignInFormComponent,
    SignUpFormComponent,
    AddressComponent,
    FooterComponent,
    PaymentComponent,
    HeaderComponent
]
})
export class CartModule { }
