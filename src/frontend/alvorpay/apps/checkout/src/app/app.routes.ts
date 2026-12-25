import { Routes } from '@angular/router';
import { CHECKOUT_ROUTES } from '@alvorpay/checkout-flow';
import { AddressPage } from './address-page/address-page';

export const appRoutes: Routes = [...CHECKOUT_ROUTES, { path: '**', component: AddressPage }];
