import { Routes } from '@angular/router';
import { permissionGuard } from '@alvorpay/authentication';

export const WEBHOOK_ROUTES: Routes = [
  {
    path: 'webhooks',
    canActivate: [permissionGuard('webhooks:read')],
    loadComponent: () => import('./webhooks-page/webhooks-page').then((f) => f.WebhooksPage),
  },
  {
    path: 'webhooks/deliveries/:id',
    canActivate: [permissionGuard('webhooks:read')],
    loadComponent: () => import('./delivery-page/delivery-page').then((f) => f.DeliveryPage),
  },
];
