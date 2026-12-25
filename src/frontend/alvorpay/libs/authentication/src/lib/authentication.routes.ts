import { Routes } from '@angular/router';
import { signedOutGuard } from './guards';

const RECOVERY_ROUTES: Routes = [
  {
    path: 'forgot-password',
    canActivate: [signedOutGuard],
    loadComponent: () =>
      import('./forgot-password/forgot-password').then((file) => file.ForgotPasswordPage),
  },
  {
    // Open to everyone: someone who is signed in may also follow a recovery link.
    path: 'reset-password',
    loadComponent: () =>
      import('./reset-password/reset-password').then((file) => file.ResetPasswordPage),
  },
];

export const AUTHENTICATION_ROUTES: Routes = [
  {
    path: 'login',
    canActivate: [signedOutGuard],
    loadComponent: () => import('./login/login').then((file) => file.LoginPage),
  },
  {
    path: 'register',
    canActivate: [signedOutGuard],
    loadComponent: () => import('./register/register').then((file) => file.RegisterPage),
  },
  ...RECOVERY_ROUTES,
];

/** For Alvor staff, who cannot create their own account. */
export const STAFF_AUTHENTICATION_ROUTES: Routes = [
  {
    path: 'login',
    canActivate: [signedOutGuard],
    data: { staff: true },
    loadComponent: () => import('./login/login').then((file) => file.LoginPage),
  },
  ...RECOVERY_ROUTES,
];
