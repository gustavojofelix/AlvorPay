import { Routes } from '@angular/router';
import { permissionGuard } from '@alvorpay/authentication';

export const OPERATIONS_ROUTES: Routes = [
  {
    path: 'dashboard',
    canActivate: [permissionGuard('platform:dashboard:read')],
    loadComponent: () => import('./dashboard/dashboard').then((f) => f.DashboardPage),
  },
  {
    path: 'transactions',
    canActivate: [permissionGuard('platform:payments:read')],
    loadComponent: () => import('./transactions/transactions').then((f) => f.TransactionsPage),
  },
  {
    path: 'transactions/:id',
    canActivate: [permissionGuard('platform:payments:read')],
    loadComponent: () => import('./payment-page/payment-page').then((f) => f.PaymentPage),
  },
  {
    path: 'reviews',
    canActivate: [permissionGuard('platform:payments:read')],
    loadComponent: () => import('./reviews-page/reviews-page').then((f) => f.ReviewsPage),
  },
  {
    path: 'providers',
    canActivate: [permissionGuard('platform:providers:read')],
    loadComponent: () => import('./providers/providers').then((f) => f.ProvidersPage),
  },
  {
    path: 'reconciliation',
    canActivate: [permissionGuard('platform:reconciliation:read')],
    loadComponent: () => import('./batches/batches').then((f) => f.BatchesPage),
  },
  {
    path: 'reconciliation/items',
    canActivate: [permissionGuard('platform:reconciliation:read')],
    loadComponent: () => import('./discrepancies/discrepancies').then((f) => f.DiscrepanciesPage),
  },
  {
    path: 'reconciliation/report',
    canActivate: [permissionGuard('platform:reconciliation:read')],
    loadComponent: () =>
      import('./reconciliation-report/reconciliation-report').then(
        (f) => f.ReconciliationReportPage,
      ),
  },
  {
    path: 'reconciliation/:id',
    canActivate: [permissionGuard('platform:reconciliation:read')],
    loadComponent: () => import('./batch-page/batch-page').then((f) => f.BatchPage),
  },
  {
    path: 'webhook-deliveries',
    canActivate: [permissionGuard('platform:webhooks:read')],
    loadComponent: () => import('./deliveries/deliveries').then((f) => f.DeliveriesPage),
  },
  {
    path: 'webhook-deliveries/:id',
    canActivate: [permissionGuard('platform:webhooks:read')],
    loadComponent: () => import('./delivery-page/delivery-page').then((f) => f.DeliveryPage),
  },
  {
    path: 'users',
    canActivate: [permissionGuard('platform:users:read')],
    loadComponent: () => import('./users/users').then((f) => f.UsersPage),
  },
  {
    path: 'users/roles',
    canActivate: [permissionGuard('platform:users:read')],
    loadComponent: () => import('./roles/roles').then((f) => f.RolesPage),
  },
  {
    path: 'audit-logs',
    canActivate: [permissionGuard('platform:audit:read')],
    loadComponent: () => import('./audit-log/audit-log').then((f) => f.AuditLogPage),
  },
];
