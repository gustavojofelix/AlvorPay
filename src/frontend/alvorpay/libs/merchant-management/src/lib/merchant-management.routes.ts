import { Routes } from '@angular/router';

export const MERCHANT_MANAGEMENT_ROUTES: Routes = [
  {
    path: 'merchants',
    loadComponent: () => import('./merchants/merchants').then((f) => f.MerchantsPage),
  },
  {
    path: 'merchants/:id',
    loadComponent: () => import('./merchant-page/merchant-page').then((f) => f.MerchantPage),
  },
  {
    path: 'applications',
    loadComponent: () => import('./applications/applications').then((f) => f.ApplicationsPage),
  },
];
