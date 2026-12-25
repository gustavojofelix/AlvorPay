import { Routes } from '@angular/router';
import { AUTHENTICATION_ROUTES, signedInGuard } from '@alvorpay/authentication';
import { API_KEY_ROUTES } from '@alvorpay/developer-tools';
import { WEBHOOK_ROUTES } from '@alvorpay/webhooks';
import { developmentRoutes } from '../environments/environment';

export const appRoutes: Routes = [
  ...AUTHENTICATION_ROUTES,
  ...developmentRoutes,
  {
    path: '',
    canActivate: [signedInGuard],
    loadComponent: () => import('./merchant-shell/merchant-shell').then((f) => f.MerchantShell),
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'dashboard' },
      {
        path: '',
        loadChildren: () => import('@alvorpay/reporting').then((f) => f.REPORTING_ROUTES),
      },
      {
        path: '',
        loadChildren: () => import('@alvorpay/transactions').then((f) => f.TRANSACTION_ROUTES),
      },
      {
        path: '',
        loadChildren: () => import('@alvorpay/merchant').then((f) => f.MERCHANT_ROUTES),
      },
      ...API_KEY_ROUTES,
      ...WEBHOOK_ROUTES,
      {
        path: '**',
        loadComponent: () => import('@alvorpay/shared/ui').then((f) => f.NotFoundPage),
      },
    ],
  },
];
