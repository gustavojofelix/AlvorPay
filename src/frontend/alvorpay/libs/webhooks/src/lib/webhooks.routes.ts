import { Routes } from '@angular/router';

export const WEBHOOK_ROUTES: Routes = [
  {
    path: 'webhooks',
    loadComponent: () => import('./webhooks-page/webhooks-page').then((f) => f.WebhooksPage),
  },
  {
    path: 'webhooks/deliveries/:id',
    loadComponent: () => import('./delivery-page/delivery-page').then((f) => f.DeliveryPage),
  },
];
