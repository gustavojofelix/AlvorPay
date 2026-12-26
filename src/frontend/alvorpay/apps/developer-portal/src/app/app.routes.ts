import { Routes } from '@angular/router';
import {
  AUTHENTICATION_ROUTES,
  openToEveryoneGuard,
  signedInGuard,
} from '@alvorpay/authentication';
import { API_KEY_ROUTES, SANDBOX_ROUTES } from '@alvorpay/developer-tools';
import { WEBHOOK_ROUTES } from '@alvorpay/webhooks';

/** The documentation is open to everyone, because it holds no data of any merchant. */
export const appRoutes: Routes = [
  ...AUTHENTICATION_ROUTES,
  {
    path: '',
    loadComponent: () => import('./developer-shell/developer-shell').then((f) => f.DeveloperShell),
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'docs' },
      {
        path: '',
        canActivate: [openToEveryoneGuard],
        loadChildren: () => import('@alvorpay/documentation').then((f) => f.DOCUMENTATION_ROUTES),
      },
      {
        path: '',
        canActivate: [signedInGuard],
        children: [...SANDBOX_ROUTES, ...API_KEY_ROUTES, ...WEBHOOK_ROUTES],
      },
      {
        path: 'no-access',
        loadComponent: () => import('@alvorpay/shared/ui').then((f) => f.NoAccessPage),
      },
      {
        path: '**',
        loadComponent: () => import('@alvorpay/shared/ui').then((f) => f.NotFoundPage),
      },
    ],
  },
];
