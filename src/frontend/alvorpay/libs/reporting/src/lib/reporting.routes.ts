import { Routes } from '@angular/router';
import { permissionGuard } from '@alvorpay/authentication';

export const REPORTING_ROUTES: Routes = [
  {
    path: 'dashboard',
    canActivate: [permissionGuard('reports:read')],
    loadComponent: () => import('./dashboard/dashboard').then((file) => file.DashboardPage),
  },
  {
    path: 'reports',
    canActivate: [permissionGuard('reports:read')],
    loadComponent: () => import('./reports/reports').then((file) => file.ReportsPage),
  },
];
