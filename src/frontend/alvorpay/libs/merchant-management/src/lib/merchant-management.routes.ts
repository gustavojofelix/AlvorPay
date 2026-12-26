import { Routes } from '@angular/router';
import { permissionGuard } from '@alvorpay/authentication';

export const MERCHANT_MANAGEMENT_ROUTES: Routes = [
  {
    path: 'merchants',
    canActivate: [permissionGuard('platform:merchants:read')],
    loadComponent: () => import('./merchants/merchants').then((f) => f.MerchantsPage),
  },
  {
    path: 'merchants/:id',
    canActivate: [permissionGuard('platform:merchants:read')],
    loadComponent: () => import('./merchant-page/merchant-page').then((f) => f.MerchantPage),
  },
  {
    path: 'applications',
    canActivate: [permissionGuard('platform:merchants:read')],
    loadComponent: () => import('./applications/applications').then((f) => f.ApplicationsPage),
  },
];
