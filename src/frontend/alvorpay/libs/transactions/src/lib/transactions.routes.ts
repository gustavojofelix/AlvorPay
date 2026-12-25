import { Routes } from '@angular/router';
import { defineTranslations } from '@alvorpay/shared/services';
import { PlannedPage } from '@alvorpay/shared/ui';

export const TRANSACTION_ROUTES: Routes = [
  {
    path: 'transactions',
    component: PlannedPage,
    data: {
      text: defineTranslations({ pt: { title: 'Transações' }, en: { title: 'Transactions' } }),
    },
  },
  {
    path: 'transactions/:id',
    component: PlannedPage,
    data: {
      text: defineTranslations({
        pt: { title: 'Detalhes da transação' },
        en: { title: 'Transaction details' },
      }),
    },
  },
  {
    path: 'refunds',
    component: PlannedPage,
    data: { text: defineTranslations({ pt: { title: 'Reembolsos' }, en: { title: 'Refunds' } }) },
  },
];
