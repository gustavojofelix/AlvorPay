import { Routes } from '@angular/router';
import { defineTranslations } from '@alvorpay/shared/services';
import { PlannedPage } from '@alvorpay/shared/ui';

export const MERCHANT_ROUTES: Routes = [
  {
    path: 'applications',
    component: PlannedPage,
    data: {
      text: defineTranslations({ pt: { title: 'Aplicações' }, en: { title: 'Applications' } }),
    },
  },
  {
    path: 'team',
    component: PlannedPage,
    data: { text: defineTranslations({ pt: { title: 'Equipa' }, en: { title: 'Team' } }) },
  },
  {
    path: 'settings',
    loadComponent: () => import('./settings/settings').then((f) => f.SettingsPage),
  },
];
