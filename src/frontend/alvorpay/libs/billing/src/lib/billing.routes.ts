import { Routes } from '@angular/router';
import { permissionGuard } from '@alvorpay/authentication';

export const BILLING_ROUTES: Routes = [
  {
    path: 'billing',
    canActivate: [permissionGuard('platform:billing:read')],
    children: [
      {
        path: '',
        loadComponent: () => import('./invoices/invoices').then((f) => f.InvoicesPage),
      },
      {
        path: 'invoices/:id',
        loadComponent: () => import('./invoice-page/invoice-page').then((f) => f.InvoicePage),
      },
      {
        path: 'subscriptions',
        loadComponent: () =>
          import('./subscriptions/subscriptions').then((f) => f.SubscriptionsPage),
      },
      {
        path: 'plans',
        loadComponent: () => import('./plans/plans').then((f) => f.PlansPage),
      },
    ],
  },
];
