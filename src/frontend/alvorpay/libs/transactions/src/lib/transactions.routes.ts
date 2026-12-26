import { Routes } from '@angular/router';
import { permissionGuard } from '@alvorpay/authentication';

export const TRANSACTION_ROUTES: Routes = [
  {
    path: 'transactions',
    canActivate: [permissionGuard('payments:read')],
    loadComponent: () => import('./transactions/transactions').then((f) => f.TransactionsPage),
  },
  {
    path: 'transactions/:id',
    canActivate: [permissionGuard('payments:read')],
    loadComponent: () =>
      import('./payment-details/payment-details').then((f) => f.PaymentDetailsPage),
  },
  {
    path: 'refunds',
    canActivate: [permissionGuard('refunds:read')],
    loadComponent: () => import('./refunds/refunds').then((f) => f.RefundsPage),
  },
];
