import { Routes } from '@angular/router';
import { AUTHENTICATION_ROUTES, signedInGuard } from '@alvorpay/authentication';
import { API_KEY_ROUTES } from '@alvorpay/developer-tools';
import { MERCHANT_ROUTES } from '@alvorpay/merchant';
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
      ...MERCHANT_ROUTES,
      ...API_KEY_ROUTES,
      ...WEBHOOK_ROUTES,
      {
        path: 'no-access',
        loadComponent: () => import('@alvorpay/shared/ui').then((f) => f.NoAccessPage),
      },
      {
        path: '**',
        loadComponent: () => import('@alvorpay/shared/ui').then((f) => f.NotFoundPage),
      },
    ],
  },
];
