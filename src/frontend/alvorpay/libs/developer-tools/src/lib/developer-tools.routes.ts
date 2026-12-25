import { Routes } from '@angular/router';
import { defineTranslations } from '@alvorpay/shared/services';
import { PlannedPage } from '@alvorpay/shared/ui';

export const DEVELOPER_TOOLS_ROUTES: Routes = [
  {
    path: 'api-keys',
    component: PlannedPage,
    data: {
      text: defineTranslations({ pt: { title: 'Chaves de API' }, en: { title: 'API keys' } }),
    },
  },
];
