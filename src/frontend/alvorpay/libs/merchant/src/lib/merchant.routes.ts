import { Routes } from '@angular/router';
import { permissionGuard } from '@alvorpay/authentication';

const loadSettings = () => import('./settings/settings').then((f) => f.SettingsPage);

/** The account of the person and the preferences, without anything of a merchant. */
export const SETTINGS_ROUTES: Routes = [{ path: 'settings', loadComponent: loadSettings }];

export const MERCHANT_ROUTES: Routes = [
  {
    path: 'applications',
    canActivate: [permissionGuard('applications:read')],
    loadComponent: () => import('./applications/applications').then((f) => f.ApplicationsPage),
  },
  {
    path: 'team',
    canActivate: [permissionGuard('members:read')],
    loadComponent: () => import('./team/team').then((f) => f.TeamPage),
  },
  {
    path: 'billing',
    canActivate: [permissionGuard('billing:read')],
    loadComponent: () => import('./billing/billing').then((f) => f.BillingPage),
  },
  {
    path: 'billing/:id',
    canActivate: [permissionGuard('billing:read')],
    loadComponent: () => import('./billing/invoice-page/invoice-page').then((f) => f.InvoicePage),
  },
  { path: 'settings', data: { business: true }, loadComponent: loadSettings },
];
