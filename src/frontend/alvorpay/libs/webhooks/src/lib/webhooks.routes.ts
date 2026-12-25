import { Routes } from '@angular/router';
import { defineTranslations } from '@alvorpay/shared/services';
import { PlannedPage } from '@alvorpay/shared/ui';

export const WEBHOOK_ROUTES: Routes = [
  {
    path: 'webhooks',
    component: PlannedPage,
    data: { text: defineTranslations({ pt: { title: 'Webhooks' }, en: { title: 'Webhooks' } }) },
  },
];
