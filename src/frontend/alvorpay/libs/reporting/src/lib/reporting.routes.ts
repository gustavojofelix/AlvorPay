import { Routes } from '@angular/router';
import { defineTranslations } from '@alvorpay/shared/services';
import { PlannedPage } from '@alvorpay/shared/ui';

export const REPORTING_ROUTES: Routes = [
  {
    path: 'dashboard',
    loadComponent: () => import('./dashboard/dashboard').then((file) => file.DashboardPage),
  },
  {
    path: 'reports',
    component: PlannedPage,
    data: { text: defineTranslations({ pt: { title: 'Relatórios' }, en: { title: 'Reports' } }) },
  },
];
