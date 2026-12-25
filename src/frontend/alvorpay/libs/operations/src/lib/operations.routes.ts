import { Routes } from '@angular/router';

export const OPERATIONS_ROUTES: Routes = [
  {
    path: 'dashboard',
    loadComponent: () => import('./dashboard/dashboard').then((f) => f.DashboardPage),
  },
  {
    path: 'transactions',
    loadComponent: () => import('./transactions/transactions').then((f) => f.TransactionsPage),
  },
  {
    path: 'transactions/:id',
    loadComponent: () => import('./payment-page/payment-page').then((f) => f.PaymentPage),
  },
  {
    path: 'reviews',
    loadComponent: () => import('./reviews-page/reviews-page').then((f) => f.ReviewsPage),
  },
  {
    path: 'providers',
    loadComponent: () => import('./providers/providers').then((f) => f.ProvidersPage),
  },
  {
    path: 'audit-logs',
    loadComponent: () => import('./audit-log/audit-log').then((f) => f.AuditLogPage),
  },
];
