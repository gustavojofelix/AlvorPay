import { Routes } from '@angular/router';

export const API_KEY_ROUTES: Routes = [
  {
    path: 'api-keys',
    loadComponent: () => import('./api-keys/api-keys').then((f) => f.ApiKeysPage),
  },
];

export const SANDBOX_ROUTES: Routes = [
  {
    path: 'sandbox',
    loadComponent: () => import('./sandbox/sandbox').then((f) => f.SandboxPage),
  },
  {
    path: 'sandbox/transactions',
    loadComponent: () =>
      import('./sandbox-transactions/sandbox-transactions').then((f) => f.SandboxTransactionsPage),
  },
  {
    path: 'sandbox/transactions/:id',
    loadComponent: () =>
      import('./sandbox-payment/sandbox-payment').then((f) => f.SandboxPaymentPage),
  },
  {
    path: 'logs',
    loadComponent: () => import('./logs/logs').then((f) => f.LogsPage),
  },
  {
    path: 'logs/:id',
    loadComponent: () => import('./log-details/log-details').then((f) => f.LogDetailsPage),
  },
];
