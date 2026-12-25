import { Routes } from '@angular/router';
import { defineTranslations } from '@alvorpay/shared/services';
import { PlannedPage } from '@alvorpay/shared/ui';

export const TRANSACTION_ROUTES: Routes = [
  {
    path: 'transactions',
    loadComponent: () => import('./transactions/transactions').then((f) => f.TransactionsPage),
  },
  {
    path: 'transactions/:id',
    loadComponent: () =>
      import('./payment-details/payment-details').then((f) => f.PaymentDetailsPage),
  },
  {
    path: 'refunds',
    component: PlannedPage,
    data: { text: defineTranslations({ pt: { title: 'Reembolsos' }, en: { title: 'Refunds' } }) },
  },
];
