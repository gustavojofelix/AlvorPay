import { Routes } from '@angular/router';
import { STAFF_AUTHENTICATION_ROUTES, signedInGuard } from '@alvorpay/authentication';

export const appRoutes: Routes = [
  ...STAFF_AUTHENTICATION_ROUTES,
  {
    path: '',
    canActivate: [signedInGuard],
    loadComponent: () => import('./admin-shell/admin-shell').then((f) => f.AdminShell),
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'dashboard' },
      {
        path: '',
        loadChildren: () => import('@alvorpay/operations').then((f) => f.OPERATIONS_ROUTES),
      },
      {
        path: '',
        loadChildren: () =>
          import('@alvorpay/merchant-management').then((f) => f.MERCHANT_MANAGEMENT_ROUTES),
      },
      {
        path: '',
        loadChildren: () => import('@alvorpay/billing').then((f) => f.BILLING_ROUTES),
      },
      {
        path: '',
        loadChildren: () => import('@alvorpay/merchant').then((f) => f.SETTINGS_ROUTES),
      },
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
