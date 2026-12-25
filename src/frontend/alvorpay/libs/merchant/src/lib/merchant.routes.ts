import { Routes } from '@angular/router';
import { defineTranslations } from '@alvorpay/shared/services';
import { PlannedPage } from '@alvorpay/shared/ui';

export const SETTINGS_ROUTES: Routes = [
  {
    path: 'settings',
    loadComponent: () => import('./settings/settings').then((f) => f.SettingsPage),
  },
];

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
  ...SETTINGS_ROUTES,
];
